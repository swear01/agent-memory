---
title: Word DOCX 大字被固定行距裁切，與 LibreOffice 中文字消失、頁數變多
scope: tools/docx
status: active
updated: 2026-12-28
tags: [docx, word, python-docx, libreoffice, fontconfig, line-spacing]
---

# Word DOCX 行距裁切與 LibreOffice 排版驗證

- 範本的 `Normal` 是固定行高、大字因此被裁切時，不要全域改 `Normal`。只在封面標題和資料表儲存格的段落設 `line_spacing = 1.2`，並確認 OOXML 是 `w:lineRule="auto"`。
- 全頁圖片的段落繼承固定行高時，圖片可能被裁切或移出可視範圍。獨立設定：取消 snap-to-grid、段前段後為 0、用單行或倍數行距，再插入圖片。

## macOS bundled headless LibreOffice 的中文字型與行距

- **PDF 裡中文整段消失。** 缺少 Fontconfig 字型目錄。寫一份工作目錄內的 `fonts.conf`，列入 `/System/Library/Fonts`、`/System/Library/Fonts/Supplemental`、`/Library/Fonts`，用 `FONTCONFIG_FILE` 指向它，並把標楷體／DFKai-SB 的 fallback 設為 `Songti TC`。不必改全域設定或安裝工具。
- **頁數變多。** 12 pt 中文正文用自動 1.4 倍行距時，fallback 字型讓行距過大。只對新正文設 `Songti TC`、固定 18 pt 行高與 `snapToGrid=false` 後正常。固定 18 pt 不能套到大字封面或全頁圖片。
- 只修封面時，可比較修正前後其餘各頁渲染圖的 hash，全部相同就證明沒影響主文與附件。

Word 匯出 PDF 卡住或字型不對見 [macOS Word 匯出 PDF](macos-word-biaukai-pdf.md)。
