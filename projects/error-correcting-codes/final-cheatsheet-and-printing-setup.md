---
title: 錯誤更正碼期末大抄排版、BasicTeX 限制與實驗室列印設定
scope: projects/error-correcting-codes
project: error-correcting-codes
status: active
confidence: high
evidence: >-
  完成 NTU Error-Correcting Codes (Correct2026) 6 頁 XeLaTeX 期末大抄與模擬考附錄，
  經 Claude Opus 5.5 審查並於 Kyocera_ECOSYS_M6635cidn 實機列印驗證。
created: 2026-12-14
updated: 2026-12-14
tags:
  - error-correcting-codes
  - xelatex
  - cheatsheet
  - printer
  - macos
---

- **雲端硬碟同步路徑**：大抄 `.tex` 與 `.pdf` 放於 `~/Library/CloudStorage/GoogleDrive-<account>/我的雲端硬碟/document/學校講義/碩一/錯誤更正碼/`。
- **macOS BasicTeX (`2026basic`) 套件限制與 XeLaTeX 排版要點**：
  - 未安裝 `enumitem`、`titlesec`、`tcolorbox`、`multirow`，需用原生 `\secbar`/`\subbar`、`fcolorbox`+`minipage`、`array`/`booktabs` 實作，並可用 `Heiti TC` 作為中文字體。
  - `twocolumn` 預設 `\flushbottom` 會在段落與圖表間拉出大塊垂直空白，務必加 `\raggedbottom`；表格改用 `{\centering ... \par}` 取代 `\begin{center}` 以消除 `\trivlist` 上下留白；`\secbar`/`\subbar` 的 `\nobreak` 須放在 `\vspace*` 之前，避免標題孤立於欄底。
- **大抄與模擬考附錄風格偏好**：純黑白列印（無深色填滿）、10pt 正文以「白話意義先行、公式換行」、能畫圖就用 TikZ（如 $n=15$ cyclotomic coset 循環圖）、避免不必要括號與 AI 腔；附錄採 7pt 密排、不加項目符號、以細灰線分隔題組。
- **實驗室印表機列印**：預設印表機為 `Kyocera_ECOSYS_M6635cidn`，A4 雙面黑白列印指令為 `lp -d Kyocera_ECOSYS_M6635cidn -o PageSize=A4 -o Duplex=DuplexNoTumble -o ColorModel=Gray <file.pdf>`。
