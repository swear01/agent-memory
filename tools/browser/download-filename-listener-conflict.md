---
title: 擴充功能的下載檔名被別的擴充搶走（onDeterminingFilename）
scope: tools/browser
status: active
updated: 2026-12-28
tags: [chrome-extension, downloads, onDeterminingFilename]
---

# 擴充功能的下載檔名被搶走

**症狀：** 某個擴充功能的錯誤頁寫著「擴充功能無法將下載的檔案命名為…，因為其他擴充功能…」，它的自訂檔名和資料夾也可能失效。訊息出現在輸的那一方，要修的是另一個；重裝受害的那個只會讓衝突反過來。

**原因：** `chrome.downloads.onDeterminingFilename` 對瀏覽器的每一次下載都會觸發。依 Chromium 的 `downloads_api.cc`，多個擴充功能同時參與時，後安裝的贏。呼叫 `suggest()` 不給檔名仍算參與，會用空檔名蓋掉別人。只要有擴充功能註冊這個監聽器，`downloads.download()` 的 `filename` 也會被忽略。

**修法：** 只在自己的下載等檔名的那段時間註冊，完成、失敗、取消時都移除。等待中的檔名存在 `storage.session`，讓 worker 重啟後能恢復；恢復時不要用頂層 `await`，見 [service worker 啟動失敗](extension-service-worker-top-level-await.md)。這段時間內剛好有別人的下載仍可能衝突，API 沒辦法完全避免。

私人細節：用 `qmd.sh --private` 搜尋「下載器錯誤顯示」
