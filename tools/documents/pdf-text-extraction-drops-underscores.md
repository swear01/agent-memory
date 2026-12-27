---
title: PDF 文字抽取會把底線變空白：用程式找出每一處
scope: tools/documents
status: active
updated: 2026-12-28
tags:
  - pdf
  - pdftotext
  - spec-reading
---

# PDF 文字抽取會把底線變空白

LaTeX 的 PDF 經 `pdftotext` 抽取後，底線常變成空白（`uint64_t` 變 `uint64 t`），因為非等寬字型裡的 `\_` 是畫出來的細線段。除了看渲染頁面，也可以用程式找出每一處：

用 `pdfplumber` 讀 `page.rects + page.lines`，找高度 ≤0.8pt、寬 1–7pt、落在文字基線上的線段，再取左右緊鄰的字，就知道哪兩個字之間少了 `_`。

- `{0,1}` 這類數學式下方的短橫也會命中，屬於誤判。
- PowerPoint 匯出的 PDF 底線是真字元，不會掉。
