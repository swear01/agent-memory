---
title: macOS Word 匯出 PDF：卡在「授與檔案存取權」、標楷體變成新細明體
scope: tools/docx
status: active
updated: 2026-12-28
tags: [word, pdf, applescript, sandbox, BiauKaiTC, PMingLiU]
---

# macOS Word 匯出 PDF

## 指定標楷體，PDF 卻是新細明體

把中文樣式與直接格式的東亞字型都設成本機的 `BiauKaiTC`，西文字型不動。用 `pdffonts` 確認內嵌的是 `BiauKaiTC-Regular`，不能只看 Word 的字型欄。

## 自動匯出卡住

- 症狀：`open -a "Microsoft Word" <檔案>` 後，AppleScript 一直讀不到該文件。先用 computer-use 列出 Word 視窗；標題是「授與檔案存取權」就是沙盒在等授權，不是檔案損毀。
- 開檔要授權該檔案，匯出 PDF 還要授權輸出資料夾。只選工作用副本和它的資料夾，不要授權整個家目錄；先前嘗試留下的對話框要取消。
- 螢幕上鎖時無法處理這些對話框，要先請使用者解鎖。

## 分頁

- 文字長度改變時讓內文自然重排，不要用強制換頁或不一致的固定行距湊頁數。

行距裁切見 [Word 行距與 LibreOffice](word-line-spacing-and-libreoffice.md)。

私人細節：用 `qmd.sh --private` 搜尋「標楷體」。
