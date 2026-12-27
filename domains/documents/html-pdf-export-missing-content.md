---
title: 匯出 HTML 或 PDF 後圖片消失、SVG 空白、公式沒渲染（WeasyPrint、Claude Slides）
scope: domains/documents
status: active
updated: 2026-12-28
tags: [weasyprint, markdown, pdf, svg, mermaid, mathml, slides, html, steam]
---

## WeasyPrint：Markdown 轉 PDF

- **`<img src="x.svg">` 在 PDF 裡空白。** 把 SVG 重寫成乾淨的 UTF-8（原檔的 `λ` 寫壞了），並在匯出腳本把 SVG 直接內嵌進 HTML 後正常。兩者沒有分開測。
- **`$$...$$` 以原始文字出現。** Markdown 轉換器沒處理公式。匯出前用 `latex2mathml` 轉成 MathML。

## Claude Slides 匯出單一 HTML

- **圖片消失。** artifact 的 `/_blob/<id>` 離開平台就讀不到，要換成 base64 內嵌。
- **改成深色底後有字看不見。** 只改 `deck.css` 的變數不夠，slide 檔裡可能有寫死的 inline 深色文字（例如 `color:#3A2A20`）。逐檔搜尋再改。
- **全版背景圖蓋住標題。** 圖片加 `z-index:-1`，並在 section 設 `isolation:isolate`。

## Steam 遊戲圖片

用 `store.steampowered.com/api/storesearch` 找 appid，再從 `api/appdetails` 讀 `header_image`（460×215）和 `screenshots`。新上架遊戲的 `capsule_616x353.jpg` 常回 404，不要自己拼網址。

私人細節：用 `qmd.sh --private` 搜尋「簡報 匯出 偏好」。
