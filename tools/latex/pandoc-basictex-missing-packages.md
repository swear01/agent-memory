---
title: pandoc 中文 PDF 壓回一頁：先改 `\parskip`，不必裝 titlesec／enumitem
scope: tools/latex
tool: pandoc
status: verified
created: 2026-11-03
updated: 2026-12-28
tags:
  - pandoc
  - xelatex
  - basictex
  - cjk
---

# pandoc 中文 PDF 壓回一頁（macOS BasicTeX，實測）

用這兩個套件會報 ``! LaTeX Error: File `titlesec.sty' not found.``（`enumitem.sty` 同）。`-H` 內容排在 pandoc 模板設定 `\parskip` 之後，所以覆寫有效。影響最大的是 `\setlength{\parskip}{3pt}`，單改它就從兩頁變一頁。

## 檢查換行

```bash
pdftotext -layout out.pdf - | grep -v '^\s*$' \
  | awk 'prev ~ /・/ && $0 ~ /^ {3,}[^ ・]/ {print "WRAP: " prev} {prev=$0}'
```

可列出條列項目被折成兩行的地方，逐條縮字到一行。
