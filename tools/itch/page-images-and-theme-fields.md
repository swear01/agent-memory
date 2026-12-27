---
title: itch.io 遊戲頁的封面、截圖、banner 與主題欄位：用上傳端點與表單設定
scope: tools/itch
tool: itch.io
status: active
updated: 2026-12-28
tags: [itch.io, browser-upload, cover, screenshot, theme, banner, selectize, redactor]
---

itch 的介面可能改變，操作前重新驗證。發布檔案、butler 與 embed 見 `agent-publishing-unity-webgl.md`。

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
- **分享連結的預覽圖兩側有模糊邊。** 預覽卡是 2:1（`twitter:image` 為 508×254），630×500 的封面較窄，兩側會被補上模糊的圖。改用 2:1 的封面（實測 960×480），標題放在中間安全區，因為 jam 列表的縮圖會裁切。換圖後預覽卡和列表縮圖都要實際看過。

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
