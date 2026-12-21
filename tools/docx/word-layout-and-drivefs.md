---
title: Word DOCX 行距裁切與 LibreOffice 排版驗證
scope: tools
status: active
confidence: high
created: 2026-09-04
updated: 2026-12-22
tags:
  - docx
  - word
  - python-docx
  - libreoffice
---

# Word DOCX 行距裁切與 LibreOffice 排版驗證

## 大字沿用固定行高會被 Word 裁切

- 若範本的 `Normal` style 為固定行高，例如 11 pt 內文搭配 `13.5 pt EXACTLY`，封面或表格中的 15.5–26 pt 文字若仍使用 `Normal`，就會繼承不足的固定行高。Microsoft Word 可能裁掉字形上下緣，即使其他 renderer 看起來勉強可讀。
- 不要為了修封面而全域改掉 `Normal`。只在封面標題及資料表儲存格段落明確設定 `line_spacing = 1.2`，並確認 OOXML 是 `w:lineRule="auto"`，讓行高隨字級擴張。
- 表格列不要設定固定高度；保留自動展開，並提供足夠的 cell margin。可用 `python-docx` 驗證 `paragraph_format.line_spacing_rule == MULTIPLE` 且 `row.height is None`。

## 全頁圖片也要隔離段落行距

- Inline image 所在段落若繼承內文的固定行高，LibreOffice 或 Word 可能把全頁圖片移出可視範圍或造成裁切。
- 圖片段落應獨立設定：取消 snap-to-grid、段前段後為 0、使用單行或倍數行距，再插入圖片。不要依賴 `Normal` 的固定行高。

## 版面修正的回歸證據

- 每次版面修改後都要重新輸出 PDF／PNG，逐頁檢查裁切、重疊與分頁。
- 若只修封面，可比較修正前後第 2 頁到最後一頁的 rendered page hashes；全部相同可證明修改沒有影響主文與附件。
- 從最終 DOCX 匯出 PDF 後，以 `pdfinfo` 確認頁數與紙張尺寸，以 `pdffonts` 確認字型已嵌入，並仍要逐頁視覺檢查。

## macOS bundled headless LibreOffice 的中文字型與行距

- bundled renderer 在缺少 Fontconfig 字型目錄時，PDF 的中文字形會整段消失。使用 task-local `fonts.conf` 列入 `/System/Library/Fonts`、`/System/Library/Fonts/Supplemental`、`/Library/Fonts`，設定 `FONTCONFIG_FILE` 指向該檔，並把標楷體／DFKai-SB fallback 設為 `Songti TC`，即可正常渲染。字型 cache 放 `<task-workspace>/work/`，不改全域設定或安裝新工具。
- 12 pt 中文正文用自動 1.4 倍行距時，fallback 字型造成行距過大、頁數增加；只對新正文設 `Songti TC`、固定 18 pt 行高與 `snapToGrid=false` 後，得到已逐頁檢查的 10 頁版面。固定 18 pt 只適用這次 12 pt 正文，不能套到大字封面或全頁圖片。
- 修改後逐頁檢查中文、裁切及分頁；未變更的封面與已簽附件可與前次渲染的 PNG bytes 比較，不能僅以 DOCX 能解析作為排版證據。
