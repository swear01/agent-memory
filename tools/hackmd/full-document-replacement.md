---
title: HackMD 整篇更新後內容重複、圖片「無法顯示圖片」
scope: tools/hackmd
status: active
updated: 2026-12-28
tags: [hackmd, codemirror, browser-automation, image-upload, hackmd-cli]
---

# HackMD 長文整篇更新

- **整篇重複。** 編輯器是 CodeMirror，直接對隱藏 textarea 呼叫 `.fill()` 可能把新稿接在舊稿後面。聚焦編輯區送 `Meta+A`（macOS 的 Chrome 上 `Control+A` 無效），確認 `.CodeMirror-selected` 存在再輸入；沒有就停止。取代前先留一份完整的本機 Markdown；存好後重開公開頁，確認各標題和結尾只出現一次、圖片實際載入。
- **「無法顯示圖片」。** 大型原圖上傳會長時間卡住，先把長邊縮到約 2000 px。
- **CLI。** `@hackmd/hackmd-cli` 2.5.0 的 `notes update` 可能在尾端多一個空白行。寫回後用 `export` 與本機全文逐位元組比對，只差尾端換行才算正常。
- 為一次性更新建立的 API token 用完立即撤銷。來源相簿連結、EXIF、GPS 不要寫進公開內容。
