---
title: Unity Web 版在瀏覽器裡出錯：shader is null、Pointer lock SecurityError、WebGPU 相容性、中文消失
scope: tools/unity
status: active
updated: 2026-12-28
tags: [unity, webgl, webgpu, urp, shader, build-cache, pointer-lock, font, devicePixelRatio, itch.io]
---

## 建置成功，載入時 shader is null

增量建置的 BuildReport 顯示 Succeeded、0 errors，瀏覽器卻出現：

```text
Cannot create required material because shader is null
Cannot initialize a LocalKeyword with a null Shader.
```

比對 BuildReport 的 `packedAssets`，故障包缺少 `CoreCopy.shader`、`CoreBlit.shader`、`CoreBlitColorAndDepth.shader`。

已驗證的修復：對 URP 設定資產執行 `ForceUpdate | ForceSynchronousImport` 重新匯入，再用 `BuildOptions.CleanBuildCache` 完整重建。沒有拆開證明是匯入狀態還是增量快取造成。

建置可能改動 URP／PlayerSettings。只還原這次造成的改動，還原後重新匯入，避免下次建置沿用舊狀態。

## 按 Esc 後馬上點畫面，跳出 alert

`Cursor.lockState = Locked` 的遊戲跳出「An error occurred running the Unity content」：

```text
SecurityError: Pointer lock cannot be acquired immediately after the user has exited the lock.
```

遊戲沒當，稍等再點就能鎖。在 `index.html` 的 `createUnityInstance` 之前加：

```js
config.errorHandler = (msg) => /pointer lock/i.test(msg);
```

回傳 true 代表已處理。用 build 後處理插入時，找不到插入點要讓 build 失敗，不然模板改版會悄悄失效。

驗證用 headful Chromium：點擊鎖定 → 連按 Esc 四次 → 再點，記錄 `dialog` 事件和 `document.pointerLockElement`。headless 或視窗不在前景時鎖不到，要先 `bring_to_front`。

## WebGPU、字型與解析度

- **shader 用 StructuredBuffer，WebGL2 無法執行。** Graphics API 只放 `WebGPU`（Unity 6.x）。2026-10 時只有桌面 Chrome／Edge 與 Safari 26+ 能跑。
- **IMGUI 的中文消失。** 網頁版沒有系統中文字型。把 OFL 字型子集（`pyftsubset --text-file=`）放進 `Resources`，並設 `GUI.skin.font`。macOS 內建的 STHeiti 不能散布。
- **Retina 螢幕很慢。** 在 `createUnityInstance` 前加 `config.devicePixelRatio = 1;`，像素量少四倍。
- 量效能不要用隱藏的瀏覽器面板，會降到 1 fps。用 Playwright Chromium 加 `--enable-unsafe-webgpu --ignore-gpu-blocklist`，看 console 的 `Unity WebGPU:` 與遊戲印的 frame time。
- `threadsSupport=false` 的建置，在 itch.io 勾選 SharedArrayBuffer 支援不會變成多執行緒。

其他建置與輸入問題見 [建置與瀏覽器驗證](webgl-build-and-browser-verification.md)，上傳見 [發布到 itch.io](../itch/agent-publishing-unity-webgl.md)。
