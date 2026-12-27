---
title: "擴充功能 service worker 有頂層 await 而啟動失敗，單元測試卻全綠"
scope: tools/browser
status: active
updated: 2026-12-28
---

# 擴充功能 service worker 有頂層 await 而啟動失敗，單元測試卻全綠

- 症狀：右鍵選單不見、背景不回訊息，`contextMenus.update` 報 `Cannot find menu item with id <id>`。先同步註冊所有喚醒事件，再用 `void restore()` 做非同步恢復（函式內自己處理錯誤）。
- 非同步 `import()` 允許頂層 await，mock chrome API 的單元測試會全綠。用 `createRequire(import.meta.url)` 同步載入背景模組，有頂層 await 時會得到 `ERR_REQUIRE_ASYNC_MODULE`，連被 import 的模組也抓得到。
- 在真實瀏覽器測時，macOS 的暫存 extension 路徑要先取 realpath 再算 extension ID，否則會看到 `ERR_BLOCKED_BY_CLIENT`。
- 不要為了修這個問題把 `downloads.onDeterminingFilename` 改成永久監聽，會[干擾其他下載器的檔名](download-filename-listener-conflict.md)。

私人細節：用 `qmd.sh --private` 搜尋「service worker 頂層 await」
