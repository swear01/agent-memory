---
title: Unity WebGL build：縮小體積、URP 改寫檔案與載入測試的陷阱
scope: tools/unity
status: verified
updated: 2026-12-28
tags: [unity, webgl, il2cpp, brotli, playwright, urp]
---

# Unity WebGL build：縮小體積與載入測試

Unity 6000.6.7f1、URP 17.6 實測。

## 縮小 build

- 採用 High stripping、IL2CPP OptimizeSize、`DiskSize`、Brotli，加上移除用不到的套件（visualscripting、timeline、multiplayer.center、collab-proxy）：wasm 從 14.2 MB 降到 7.56 MB，data 從 3.86 MB 降到 2.27 MB（6000.4.7f1 時量的）。
- 不採用 `DiskSizeLTO`：單獨開的結果比上述組合大，build 約 79 分鐘。「上述組合再加 LTO」沒有數據。
- Web code optimization 存在 Editor 的 `UnityEditor.WebGL.UserBuildSettings.codeOptimization`，不在 git 追蹤的設定裡。build 腳本每次先設 `WasmCodeOptimization.DiskSize`，並檢查 strip、IL2CPP、compression、fallback，不符就失敗。
- Brotli 加 Decompression Fallback 會讓 `Web.loader.js` 從 48 KB 變 118 KB（內含 decoder），總量仍大幅下降。

## 升級後工作樹一直是髒的

- 第一次 6000.6 Web build 會改寫 URP assets 與 GraphicsSettings（`UniversalRP.asset`、`UniversalRenderPipelineGlobalSettings.asset`、`DefaultVolumeProfile.asset`、`ProjectSettings/GraphicsSettings.asset`）。這是 URP migration，直接 commit。之後在一次性 checkout 裡又被重新序列化的，還原即可。

## 載入測試

- 6000.6 的 loader 在回應沒有 `Content-Length` 時會在 console 警告。本機靜態伺服器要送這個標頭，否則「console 要乾淨」的檢查會失敗。
- 先確認真的進了關卡（等遊戲送出的事件），再量移動。瞬間按放 Unity 常收不到，走路用 Playwright `keyboard.down`／`keyboard.up`；按鍵被吞時，方向鍵可能只移動選單光標，像素檢查會誤判通過。
- 用「新出現像素平均 x − 消失像素平均 x」量位移是錯的：位移小於 sprite 寬度時結果恆等於寬度。改比較兩張畫面中玩家專用色像素的 centroid。
- 自訂模板載入失敗時也可能隱藏 loading 畫面，先斷言錯誤元素是隱藏的。HTTP 404 不會觸發 Playwright `requestfailed`。
- `Hidden/CoreSRP/CoreCopy`、`Hidden/Universal/HDRDebugView` 的「shader is not supported on this GPU」在縮小前就有，不是 stripping 造成。

## smoke 不穩定

- **每次失敗在不同關** 是負載（同機開多個 Editor、load 30–50）。先看 load，只重跑一次。
- **同一步重複失敗就不是負載。** 檢查條件可能只在截圖剛好拍到半空時才過。改成檢查動作必然造成的狀態變化。
- 錄好的輸入路線，另外測「每段邊界移動一幀」還過不過，抓出太脆弱的路線。
- 改視窗大小後，等 canvas 本身的尺寸更新再截圖；只等 `innerWidth`／`innerHeight` 會搶先。

相關：[部署到 Cloudflare Pages](webgl-cloudflare-pages-deploy.md)、[建置與瀏覽器驗證](webgl-build-and-browser-verification.md)

私人細節：用 `qmd.sh --private` 搜尋「webgl build size and smoke tests」。
