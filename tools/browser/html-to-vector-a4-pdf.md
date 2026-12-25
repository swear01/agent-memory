---
title: Webview 無法 page.pdf() 時改用 Headless Chromium 產出向量 A4 PDF
scope: tools/browser
status: verified
updated: 2026-12-26
tags:
  - browser
  - chromium
  - pdf
  - print
---

當內建 webview 瀏覽器不支援 `page.pdf()` 時，若直接拿視窗截圖（例如約 724×1024 px）以 `sips -s format pdf` 轉成 PDF，放大或列印成 A4 時會明顯模糊，因為裡面只有低 DPI 點陣圖。

- **正確做法**：改從頁面擷取完整 `outerHTML`、列印樣式表（CSS）與必要的靜態圖片資源，補上 `@page { size: A4 portrait; margin: ... }` 與適當的 CJK 字型 fallback，再交由本機 headless Chromium 輸出真正的向量 PDF：
  ```bash
  "/Applications/Chromium.app/Contents/MacOS/Chromium" \
    --headless=new --disable-gpu --no-pdf-header-footer \
    --print-to-pdf="output.pdf" "file:///path/to/page.html"
  ```
- **驗證方式**：用 `pdfinfo` 檢查 `Pages`（避免多出一頁空白）與 `Page size`（A4 約 `595 x 842 pts`），並實際開圖檢視版面、邊框、中文字型與圖片解析度。
