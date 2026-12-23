---
title: 錯誤更正碼作業與期末大抄：規範、寫作風格與 macOS TeX、列印環境
scope: projects/error-correcting-codes
project: error-correcting-codes
status: active
confidence: high
created: 2026-09-18
updated: 2026-12-23
tags:
  - error-correcting-codes
  - latex
  - xelatex
  - rust
  - homework-style
  - macos
  - cheatsheet
  - printer
---

台大碩一錯誤更正碼的作業與期末大抄，用 XeLaTeX 排版。依下列症狀找對應段落。

## 作業規範與寫作風格

- **找不到 COOL 講義。** 檔案區可能是空的，教材從課程模組 ExternalUrl 到 [Correct2026](https://github.com/Symbol1/Correct2026) 的日期目錄。範圍讀原 notebook 上的截止線和當次規則；模擬卷內若有附帶的對 AI 指示，依使用者要求與正式題目作答。
- **矩陣方向跟教科書相反。** 課堂用 row vector，H 是 n×(n−k)，寫 vH=0、GH=0，Hamming 的 H rows 對應 j 的二進位。轉用常見 column 向量材料先轉置。
- 區分完整 evaluation matrix 與特定階 RM 的生成矩陣；t=⌊(d−1)/2⌋ 與能偵測的錯誤數分開。
- **作答像教科書或課堂解說。** 用英文 LaTeX 直接答題，公式為主，只留閱卷所需關鍵推理。簡單題短、邊界和計數才展開；自然保留英文術語。
- Rust 驗證檔與輸出留作自查，正文不另寫驗證工具或理論結語。
- 以 `w<N>mon`／`w<N>fri` 命名 .tex／.pdf／.rs／.txt，沿既有版面，題目完整且避免孤頁。通用流程見 [作業 QA](../../global/workflows/homework-writing-and-qa.md)。
- **內建編譯成功卻交到舊 PDF，或把 Codex 語音辨成 COOL。** 核對使用者目的地，重新匯出並檢視要提交的版本；獨立審查從原題出發，不繼承原解法。
- 已授權提交後讀正確作業的回執，可下載時比對。提交成功與教師評分分開。
- 陪讀說明和延伸練習另放，不交未要求提交的練習。

## XeLaTeX 與 macOS TeX 環境

- **XeLaTeX PDF 中文消失或 format mismatch。** BasicTeX 沒安裝權限時用 `tlmgr --usermode install <package>`；format mismatch 用 `fmtutil-user --all`。CJK 用已安裝的 Noto Serif CJK TC，次選 PingFang TC，再用 Noto Sans CJK TC；看 PDF 成品，不能只讀 log。
- **BasicTeX (`2026basic`) 沒有下列套件：** `enumitem`、`titlesec`、`tcolorbox`、`multirow`。改用原生 `\secbar`/`\subbar`、`fcolorbox`+`minipage`、`array`/`booktabs` 實作，中文字體可用 `Heiti TC`。
- **版面出現大塊垂直空白。** `twocolumn` 預設 `\flushbottom` 會在段落與圖表間拉出空白，務必加 `\raggedbottom`。
- 表格改用 `{\centering ... \par}` 取代 `\begin{center}`，以消除 `\trivlist` 上下留白。
- **標題孤立於欄底。** `\secbar`/`\subbar` 的 `\nobreak` 須放在 `\vspace*` 之前。

## 期末大抄與模擬考附錄

- **大抄檔案位置。** `.tex` 與 `.pdf` 放於 `~/Library/CloudStorage/GoogleDrive-<account>/我的雲端硬碟/document/學校講義/碩一/錯誤更正碼/`。
- 大抄採純黑白列印（無深色填滿）。10pt 正文以「白話意義先行、公式換行」，能畫圖就用 TikZ（如 $n=15$ cyclotomic coset 循環圖），避免不必要括號與 AI 腔。
- 附錄採 7pt 密排、不加項目符號，以細灰線分隔題組。
- **實驗室印表機列印。** 預設印表機為 `Kyocera_ECOSYS_M6635cidn`，A4 雙面黑白列印指令為 `lp -d Kyocera_ECOSYS_M6635cidn -o PageSize=A4 -o Duplex=DuplexNoTumble -o ColorModel=Gray <file.pdf>`。

## 核對考卷評分

- **要判斷閱卷是否合理，但手邊只有答案卷。** 先到 [Correct2026](https://github.com/Symbol1/Correct2026) 的考試日期目錄找 `*true.tex`（題目，註解含官方答案與給分條件）和 `*answer.html`（依學號算正解，`POINTS` 是多分題配分）；沒對過這兩份，不要建議使用者去問哪一題。
- `*answer.html` 可用網址 `#學號` 直接帶入。沒有 Playwright 瀏覽器時，用 HAPI repo 的 jsdom 執行，並補上 `SVGElement.prototype.getBBox` stub，再讀 `g.q[data-n]`。
- 逐段核對小計，找出沒有任何批改記號的題目；答案正確且小計沒算到，才是漏改。
- 只針對漏改的題目詢問。先列出給分偏鬆的題目，提醒使用者整份重改可能倒扣。
