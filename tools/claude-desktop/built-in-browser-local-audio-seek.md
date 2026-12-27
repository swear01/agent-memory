---
title: 內建瀏覽器測試本機檔案：file:// 是靜態快照、錨點不跳、音訊跳播從 0 開始、Copy 不進剪貼簿
scope: tools/claude-desktop
status: active
created: 2026-11-30
updated: 2026-12-28
tags: [claude-desktop, built-in-browser, file-url, audio, http-range, clipboard, testing]
---

- `preview_start` 開專案外的 `file://` 路徑，會變成 `data:` 快照：相對路徑的音檔、JS、存檔按鈕、偵測同資料夾檔案都不會動，畫面一律是淺色，同頁 `#錨點` 連結點了不跳，`javascript_exec` 回 `This tab shows a local file, not a web page`。改過檔案後窗格可能還是舊的；使用者說「沒改到」時先重新載入。
- 互動測試用無頭 Chromium 直接開 `file://`，最接近使用者雙擊檔案。
- `python3 -m http.server` 不支援 Range，音訊跳播永遠從 0 開始。這只是測試環境問題；使用者用 `file://` 直接開可以 seek，不必改頁面。
- 按了頁面上的 Copy，`pbpaste` 仍是舊內容。要把只顯示一次的金鑰交給本機腳本時，請使用者在自己的瀏覽器建立並複製，腳本再從 `pbpaste` 讀，只印前綴和長度核對。窗格關掉後金鑰就拿不回來，要撤銷重建。
