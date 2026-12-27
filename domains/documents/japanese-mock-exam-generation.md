---
title: "自製日文模擬考：讀音標記、聽力音檔與課次對應"
scope: domains/documents
status: verified
updated: 2026-12-28
tags: [日文, 模擬考, ruby, TTS, PDF, みんなの日本語]
---

# 自製日文模擬考

用自己出的練習題做試卷 PDF 與聽力 MP3。

- **讀音。** 原稿用 `{漢字|かな}` 標記，產生時轉成 `<ruby>`，再用 headless Chromium 輸出 PDF（見 [HTML 轉向量 PDF](../../tools/browser/headless-chromium-without-chrome.md)）。
- **聽力。** macOS `say` 有日文女聲 Kyoko、男聲 Reed，可分角色合成，再用 `ffmpeg` 接成 MP3。
- **試題和解答分開輸出。** 聽力原稿放在解答那份。
- **期中、期末共用產生器。** 把輸出資料夾、標籤、試題、解答和音訊資料做成函式參數。腳本要 import 同目錄模組時，不能用 `python3 -I`。

## 找其他教材的練習題

同課本找不到題目時，依文法而不是課號對應。《大学の日本語 ともだち Vol.2》與《みんなの日本語》的大致對應：

| ともだち Vol.2 | みんなの日本語 |
|---|---|
| L13 | 15、17 課 |
| L14 | 27 課（可能形）、18 課 |
| L15 | 29–30 課（自他動詞＋ている／てある）、19 課 |

日文網站的 zip 檔名解壓失敗時，用 cp932 解碼檔名。

私人細節：用 qmd.sh --private 搜尋「日文 模擬考 格式」。
