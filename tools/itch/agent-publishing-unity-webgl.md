---
title: 從 agent session 發布 Unity WebGL 到 itch.io（butler、CDN 壓縮、embed、jam 投稿）
scope: tools/itch
tool: itch.io
status: active
created: 2026-10-20
updated: 2026-12-28
tags: [itch.io, butler, Unity, WebGL, WebGPU, unityweb, Content-Encoding, browser-upload, theme, jam]
---

itch.io 的 Unity WebGL 發布與頁面設定有數個陷阱。之後 itch 介面或工具版本可能改變，操作前要重新驗證。WebGPU 與瀏覽器執行時錯誤見 [Unity Web 執行時錯誤](../unity/webgl-browser-runtime-errors.md)；Godot 匯出與頁面細節見 `godot-web-export-and-page-notes.md`；封面、截圖、banner、主題與表單欄位見 `page-images-and-theme-fields.md`。

## 大型 HTML5 zip 無法用瀏覽器上傳

- Claude in Chrome 的 `file_upload` 單次總大小必須小於 10 MB；18 MB 的 Unity WebGL zip 無法用它上傳。
- 內建瀏覽器 pane 沒有檔案上傳工具。不要從 `https://itch.io` 頁面 `fetch('http://127.0.0.1:…')` 送檔，會出現 `Failed to fetch`，iframe 也會被擋。
- `window.open` 會在同一個 tab 導航，未存檔的表單內容會遺失。
- 改用 itch 官方 butler：
  1. 到 `https://broth.itch.zone/butler/darwin-arm64/LATEST` 查版本，下載 `/<version>/archive/default`。
  2. 解壓到 `~/.local/share/butler/<version>/`，必須保留 `7z.so`、`libc7zip.dylib`。
  3. 把 `~/.local/bin/butler` 連到該版本。
- 官方 15.32.0 由 `Developer ID Application: itch corp. (AK2D34UDP2)` 簽章並 notarize。
- 不要用 Homebrew 的 `butler` cask，那是 Many Tricks 的無關 App。
- `butler login` 會開瀏覽器授權，必須由使用者本人執行。
- 推送格式：`butler push <zip> <user>/<game>:html5 --userversion <commit>`。新 channel 的 upload 會自動勾「This file will be played in the browser」。
- `butler status` 的 `<` 只代表仍在處理，API 也可能 timeout。不要一直等 `<` 消失。判斷完成的方法：遊戲頁 iframe 出現 `html-classic.itch.zone/html/<upload>-<build>/`，且公開頁可下載、iframe 可載入。

## itch CDN 與 Unity 壓縮檔

- itch 依內容偵測 gzip。`.unityweb` 會帶 `Content-Encoding: gzip`；`.wasm.unityweb` 的 `content-type` 是 `application/octet-stream`；`index.html` 與 `.js` 也會被 CDN gzip。
- Unity gzip + Decompression Fallback 在 itch（瀏覽器原生解壓）與無 header 的靜態伺服器（JS fallback）都能載入，不需要改 Player 設定。
- `Web.data.unityweb` 出現 304 + `net::ERR_ABORTED`，並伴隨 `[UnityCache] ... successfully revalidated and served from the browser cache`，是 Unity data caching 重新驗證的正常現象。
- Playwright 的 `request.headers()` 看不到 `if-none-match`。驗證 conditional request 時不能靠它判斷。

## 多個 upload 與 embed

- 同一專案有 mac／windows／html5 等多個 upload 時，「This file will be played in the browser」可能勾到錯的 upload（曾勾到 mac zip）。結果公開頁顯示 "The developer has not uploaded a game yet..."，mac zip 也從下載清單消失。存檔後逐一讀 `upload[<id>][embed]`，確認只有 html5 那個是 true。
- embed 的 upload 不會渲染平台勾選框。取消 embed 後要先存檔並重新整理，`upload[<id>][p_osx]` 等勾選框才會出現，再勾平台並存檔。
- Unity 預設 WebGL 模板在 canvas 下方有約 38px 的 footer。itch embed 高度設為 canvas 高度 + 40（例如 canvas 960×600，embed 設 960×640），footer 才不會被切掉。

## Jam 投稿

- Jam「Submit your project」對話框的專案 `<select>` 用一般 `form_input` 不會更新 React 狀態。改用原生 `HTMLSelectElement.prototype.value` setter 設值並 dispatch `change`。
- 公開與投稿都要使用者逐項明確同意。
