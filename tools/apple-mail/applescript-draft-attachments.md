---
title: Apple Mail 草稿：收件人欄空白、刪不掉已存草稿、MIME 少一張照片
scope: tools/apple-mail
status: active
confidence: high
created: 2026-10-20
updated: 2026-12-28
tags: [apple-mail, applescript, attachments]
---

- **草稿視窗的收件人是空的，`osascript` 卻執行成功。** 當時判斷是視窗已開啟（`visible:true`）後才加的收件人不會顯示；先加好收件人、重建草稿後正常。可改用 `visible:false` 建立，加完收件人和附件，最後才 `set visible of m to true`（未驗證）。已開啟的草稿改不動時，關掉重建一份，並告訴使用者草稿匣可能留下舊版。
- 草稿的 `count of attachments of outgoing message` 曾回 0，讀 `mail attachments` 可能報 `-1728`，不代表沒附上。看草稿視窗核對；寄出後用 Sent 裡那封信的 `count of mail attachments` 讀回。
- `close m saving no` 不會移除已儲存的草稿。需要移除時只處理已核對的目標草稿，並重新整理後讀回，因為同步可能略有延遲。
- **草稿有兩張照片，MIME 卻只見一張。** 等附件載入完成再讀已儲存的 MIME，逐一對照全部附件的原始 bytes。Rich text 的 U+2028、純文字的引文符號與附件占位，不代表 HTML 正文被改。

私人細節：用 `qmd.sh --private` 搜尋「Apple Mail 附檔」
