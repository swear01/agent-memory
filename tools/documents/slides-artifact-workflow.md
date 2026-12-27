---
title: Claude Slides artifact 簡報：檔案結構、更新、溢出檢查與 Gemini 審稿
scope: tools/documents
tool: Claude Artifact (Slides type), agy/Gemini, Pillow, pdftoppm
status: active
updated: 2026-12-28
tags: [slides, artifact, presentation, speaker-notes, pptx]
---

# Claude Slides artifact 簡報

## 檔案與更新

- 檔案：`project/deck.json`（order、sections）、`project/deck.css`、`project/slides/<id>.html`（一個 1920×1080 `<section>`，備註在 `<aside>`）。
- 更新：publish 帶 `url`、`root`、`file_path`=deck.json，`files` 只放改到的 slide。圖片先用 `asset: true` 上傳，引用回傳的 `/_blob/<id>`。
- 驗證：內建瀏覽器 viewport 1600×1000，導航後等約 18 秒。出現「This artifact didn't start」時多等一下或按 Try again。逐張點縮圖看是否溢出，結束時 viewport 回 desktop。
- 版面溢出時先刪一列、縮 margin、縮短字，不要先縮字級。
- 使用者可能在 viewer 裡直接改過，先讀回線上版本比對再發布，否則會蓋掉。
- 從 `order` 拿掉的頁如果檔案還在，會排在最後面顯示。不用的頁也要從 artifact 刪除。
- 不在本 session 允許路徑內的圖片要逐張用 `file_path` 上傳；混在 `file_paths` 會整批被拒。
- 本機渲染的假象：絕對定位的圖片蓋住文字，是預覽少了 viewer 的層級規則，在測試頁補 `z-index` 再判斷；`/_blob` 圖片本機載入不到，裁切只能在線上版確認。

## 素材

- Steam 商店截圖可能來自舊版本：TIS-100 官方圖的按鈕寫 PLAY，現行版本是 RUN。UI 文字以實機截圖核對。
- 圖片裁切用 `uv run --with pillow python`；macOS `sips -c` 的 cropOffset 不生效。純圖片 PDF 用 `pdftoppm` 轉頁再裁。
## 用 Gemini 審稿

- `agy -p "<prompt>" --model gemini-4-hydrogen-high --print-timeout 600s`。每條意見都要查證：它會說錯按鈕名與指令，也會抓到真問題。
- agy 非互動模式會拒絕 read_file，結果沒有輸出。把所有內容直接寫進 prompt，開頭加「不要使用任何工具或讀檔」，並在空目錄執行。
- 要深改講稿時，先請 Gemini 列出缺少的資訊，向講者問到答案再改寫，不要只用手邊素材硬寫。
- 模型潤稿會改到原文引句（繁轉簡、刪掉改變語意的詞）。潤稿後用程式比對引號內容、數字、英文代碼、簡體字與「推論」標記，有差異的那一行退回原文。潤過的標題可能變長，要重查溢出。

## pptx 渲染檢查

- macOS 有 PowerPoint 時，用 osascript 讓它匯出 PDF（輸出在 `~/Library/Containers/com.microsoft.Powerpoint/Data/` 之下），再用 `pdftoppm` 和 `montage` 拼成總覽圖，比 LibreOffice 準。同名簡報如果已經開著，要先關掉。
- **osascript 匯出報 `-9074` 或 `-50`，`count of presentations` 是 0。** 重跑、改檔名、改輸出位置、重開 app、改用 Keynote（`-1712`）都沒用；同時 `screencapture` 報 `could not create image from display`。推測是螢幕上鎖或有對話框在等人（未驗證）。停止重試，請使用者看螢幕。
- 白底文件圖改成深色底：在 Lab 色彩空間反轉 L 通道，再用 Screen 混合主題深色。照片用 sharp `fit:cover` 裁切，不要拉伸。

私人細節：私人庫 `profile/game-talk-deck-preferences.md`
