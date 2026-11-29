---
title: 內建瀏覽器測試本機音訊播放器：file:// 是靜態快照、python http.server 不能 seek
scope: global
status: active
created: 2026-11-30
updated: 2026-11-30
tags: [claude-desktop, built-in-browser, audio, http-range, testing]
---

# 內建瀏覽器測本機音訊播放器

情境：在 Claude 桌面版內建瀏覽器驗證一個讀本機音檔、要點擊跳播（`audio.currentTime = t`）的 HTML。

症狀與正確做法：

- `preview_start` 開專案外的 `file://` 路徑，會變成 `data:` 靜態快照，相對路徑的音檔與 JS 互動都測不到。改用本機 HTTP server。
- `python3 -m http.server` 不支援 HTTP Range：`audio.seekable` 只有 `[0,0]`，設 `currentTime` 被忽略、永遠從 0 播。這是測試環境問題，不是頁面 bug；使用者用 `file://` 直接開是可以 seek 的。
- 改用支援 Range（回 206 + `Content-Range` + `Accept-Ranges`）的 server：覆寫 `SimpleHTTPRequestHandler.send_head` 約 15 行即可，或其他支援 Range 的靜態 server。

檢查：在頁面執行 `au.seekable.end(0)` 應等於音檔長度；點某列後 `au.currentTime` 應落在該列的起訖時間內。測試時 `au.muted = true` 避免出聲。
