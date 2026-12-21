---
title: 從 agent session 發布 Unity WebGL 到 itch.io（butler、圖片上傳、主題截圖）
scope: tools/itch
tool: itch.io
status: active
created: 2026-10-20
updated: 2026-12-22
tags: [itch.io, butler, Unity, WebGL, WebGPU, unityweb, Content-Encoding, browser-upload, theme, jam]
---

itch.io 的 Unity WebGL 發布與頁面設定有數個陷阱。之後 itch 介面或工具版本可能改變，操作前要重新驗證。Unity WebGPU 見 `unity-webgpu-web-build.md`；Godot 匯出與頁面細節見 `godot-web-export-and-page-notes.md`。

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

## 封面與截圖：itch 上傳端點 + shell curl

不要用瀏覽器傳圖檔。以下流程在已登入的編輯頁執行。

封面：
1. 用頁面 JS `POST /dashboard/upload-image?type=cover`，body 為 urlencoded：`csrf_token`、`filename`、`thumb_size=cover_big`、`action=prepare`、`width`、`height`。
   - `csrf_token` 取自 `input[name=csrf_token]`。`meta[name=csrf_token]` 的值會回 `mismatched token`。
2. 回傳的 `action`（`https://itchio.commondatastorage.googleapis.com`）、`post_params`（`acl`、`key`、`GoogleAccessId`、`policy`、`signature`）、`success_url`、`upload_id`。`post_params` 是一次性的，約 2 小時到期，不要寫進 memory。
3. shell 端 `curl -X POST <action>`，每個 post_param 都用 `--form-string`，最後用 `-F "file=@<圖>;type=image/jpeg"` 傳檔。回 204 即成功。
4. 頁面 JS 帶 `csrf_token` POST `success_url`，回 `{success:true, upload:{id}}`。
5. 把 `input[name="game[cover_image_id]"]` 設成該 id，然後按 Save。
- 圖檔大小不受 token 限制（上限 3 MB），可直接傳 630×500 原圖。
- 驗證：公開 `data.json` 的 `cover_image` 變成新 id，並下載 `https://itchio.commondatastorage.googleapis.com/img/<id>.jpg` 與來源檔比對 SHA-256。

截圖：
- 不能用 `/dashboard/upload-image?type=screenshot`。它會回 success，但圖不會掛到遊戲上。
- 改在編輯頁 JS `POST /game/edit/<game_id>/upload/prepare`（`csrf_token`、`filename`、`width`、`height`），`post_params` 照封面流程用 shell curl 傳到 GCS（回 204）。
- 再 POST `success_url`（`/game/edit/<id>/image/success/<upload_id>`），body 為 `csrf_token`、`type=screenshot`、`thumb_size=editor_preview`，回 `{ready:true}` 即掛上。
- 驗證：公開頁 `.screenshot_list img` 的數量。

圖片驗證：
- 從公開頁 `og:image` 取 `/original/`，檢查尺寸與全白或透明列，並與來源比對 RGBA bytes。
- `ImageChops.difference(...).getbbox()` 在 RGBA 只看 alpha，可能漏掉 RGB 差異。
- 像素精確放大時，逐像素複製後要驗完整解碼 bytes。`drawImage` 關閉平滑也可能改變像素。
- 縮圖能載入不代表原檔正確。舊版瀏覽器曾遺失手動轉碼的圖片資料，縮圖正常但原檔整片空白。

## 主題、banner 與描述

- 嵌入寬 960 時，主題 Layout → Screenshots 的 `Auto` 會解析成隱藏（`.view_game_page .right_col{display:none}`）。在 Edit theme 選 `Sidebar` 並存檔，截圖才會出現在說明旁。
- banner 與背景圖：`POST /dashboard/upload-image?game_id=<id>`，流程同封面。
- 主題欄位：`layout[bg_color]`、`layout[banner_image][image_id]`、`layout[background_image][image_id|repeat|position|attach]`（例如 `no-repeat`、`align_center`、`fixed`），`layout[bg2_alpha]` 調整內容卡透明度。
- 整份表單 urlencoded 加上 `X-Requested-With`，POST 到 `https://<user>.itch.io/<game>/edit`，回 `{"success":true}`。
- Embed 寬高欄位由 widget 控制，直接設定 value 不生效，需真實點選並輸入。
- 描述用 Redactor：`$(textarea).redactor('code.set', html)`，再讀回具名 `game[description]` 確認。
- 編輯頁的 `game[type]` 是 selectize：`document.querySelector('[name="game[type]"]').selectize.setValue('html')`。
- 隱藏欄位值：
  - Pricing「No payments」對應 `game[payment_mode]=disable_payments`；`free` 是「$0 or donate」。
  - `game[genre]` 用小寫，例如 `educational`。
  - `game[tags]` 以逗號分隔，最多 10 個。
  - `game[instructions]` 是下載與安裝說明的 HTML。
  - `game[published]` 為 `draft`、`restricted`、`published` 之一。
- 改值時用 `new FormData(form)` 後 POST 到 `form.action`，比點 widget 可靠。改完重新載入，讀回每個欄位確認。

## 多個 upload 與 embed

- 同一專案有 mac／windows／html5 等多個 upload 時，「This file will be played in the browser」可能勾到錯的 upload（曾勾到 mac zip）。結果公開頁顯示 "The developer has not uploaded a game yet..."，mac zip 也從下載清單消失。存檔後逐一讀 `upload[<id>][embed]`，確認只有 html5 那個是 true。
- embed 的 upload 不會渲染平台勾選框。取消 embed 後要先存檔並重新整理，`upload[<id>][p_osx]` 等勾選框才會出現，再勾平台並存檔。
- Unity 預設 WebGL 模板在 canvas 下方有約 38px 的 footer。itch embed 高度設為 canvas 高度 + 40（例如 canvas 960×600，embed 設 960×640），footer 才不會被切掉。

## Jam 投稿

- Jam「Submit your project」對話框的專案 `<select>` 用一般 `form_input` 不會更新 React 狀態。改用原生 `HTMLSelectElement.prototype.value` setter 設值並 dispatch `change`。
- 確認 Requirements 顯示通過後再按 Submit。
- 公開與投稿都要使用者逐項明確同意。
