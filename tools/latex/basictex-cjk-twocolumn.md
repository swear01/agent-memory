---
title: "BasicTeX 2026 缺哪些套件、CJK 字型與雙欄留白"
scope: tools/latex
status: verified
updated: 2026-12-28
---

# BasicTeX 2026 缺哪些套件、CJK 字型與雙欄留白

- BasicTeX 2026 沒有 `enumitem`、`titlesec`、`tcolorbox`、`multirow`、`algorithm`、`algpseudocode`、`pgfplots`、`circuitikz`、`needspace`；可用自訂標題巨集、內建 `enumerate`、`fcolorbox`+`minipage`、`array`／`booktabs`，與 `\fbox` 偽代碼區塊代替。`tikz`、`fancyhdr`、`xcolor`、`hyperref`、`ragged2e` 可直接用。
- Windows 要省空間時用 TinyTeX-0 再以 `tlmgr install` 補套件；加上 xeCJK、公式與 pgfplots 約 500 MB，完整 TeX Live 約 7 GB。variable font 版的 Noto Serif 會讓 XeLaTeX 編譯失敗，退回 PMingLiU。
- **`kpsewhich` 找得到 class，編譯卻失敗。** 命中的可能是工作目錄裡下載失敗的同名 HTML。看解析路徑與檔案內容，再到乾淨目錄做最小編譯（未實測）。
- CJK 中文消失時依序試 Noto Serif CJK TC、PingFang TC、Noto Sans CJK TC；看 PDF 成品，不能只讀 log。
- `\begin{center}` 的上下留白改用 `{\centering ... \par}`。
- 標題孤立在欄底時，`\nobreak` 要放在 `\vspace*` 之前。
- **圖文並排留下大塊空白。** 左側文字比右側圖高，縮 `\vspace` 沒有用。左側只留與圖等高的文字，其餘移到下方全寬排。
- booktabs 的額外間距：`\abovetopsep`、`\belowbottomsep` 設 0pt，`\aboverulesep`、`\belowrulesep` 設 1pt。

私人細節：用 `qmd.sh --private` 搜尋「macOS TeX 列印環境」。
