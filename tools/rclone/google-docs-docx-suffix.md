---
title: 寫入 Google Docs 逾時後，怎麼判斷文件有沒有被改過
scope: tools/rclone
status: active
updated: 2026-12-28
tags: [rclone, google-drive, google-docs, revisions, timeout]
---

# 寫入 Google Docs 逾時後，怎麼判斷文件有沒有被改過

原生文件的 revisions 清單會被精簡，筆數不等於版本數。看 Drive API `files.get` 的 `version` 和 `modifiedTime`，先這樣讀回再決定要不要重做。`files.get` 的 `mimeType` 是 `application/vnd.google-apps.document` 才是原生文件；rclone 顯示的 `.docx` 只是匯出副檔名。
