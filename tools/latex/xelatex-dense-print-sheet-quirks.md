---
title: XeLaTeX 高密度黑白參考資料的排版陷阱（粗體過粗、符號缺字、欄底空白、PDF 沒有文字）
scope: tools/latex
tool: xelatex
status: active
created: 2026-10-19
updated: 2026-12-28
tags:
  - xelatex
  - xecjk
  - multicol
---

# XeLaTeX 高密度黑白參考資料的排版陷阱

2026-10-19 在 macOS（BasicTeX 2026）排 A4 雙欄、5 mm 邊距的高密度參考資料時實測。

## xeCJK 的 Noto Sans CJK TC 粗體會抓成 Black

只寫 `\setCJKmainfont{Noto Sans CJK TC}` 時，`\bfseries` 的中文落在 `NotoSansCJKtc-Black`，印出來過粗。要明確指定：

```latex
\setCJKmainfont{Noto Sans CJK TC}[BoldFont={Noto Sans CJK TC Bold}]
```

用 `pdffonts` 確認嵌入的是 `NotoSansCJKtc-Bold`，不要只看 PDF 有產生。

## `File ended while scanning use of \TX@get@body`

`\begin{tabularx}` 與 `\end{tabularx}` 不能拆到不同巨集，直接寫完整環境。

## 欄底空白變多

`\vspace{0pt plus 4\baselineskip}\penalty-150\vspace{0pt plus -4\baselineskip}` 這種「標題前預留空間」在 `\raggedcolumns` 下會讓欄底空白變多；高密度版面直接用 `\par` 比較好。

## 符號缺字

Latin Modern 沒有 `⇒ ⇔ ≡ ①` 等 Unicode 符號，會出現 `Missing character`。兩種解法擇一：換成 `unicode-math` + `STIX Two Math`，或把該區段交給 CJK 字型：

```latex
\xeCJKDeclareCharClass{CJK}{"2190 -> "22FF, "2460 -> "24FF, "25A0 -> "25FF}
```

## 黑白列印

細襯線字（Latin Modern）黑白影印偏淡；Arial + Noto Sans CJK TC + STIX Two Math 筆畫較粗。

## 編譯成功，PDF 卻沒有文字或字型不對

- lualatex 產生三頁小檔，log 有 `nullfont`，`pdffonts` 沒有字型，抽出的文字只有換頁。改用 tectonic 後有嵌入字型，但 family 是 JP，不是要求的 TC。用 `pdffonts` 看 family，用 `pdftotext` 看文字。
- 沒有 overfull 仍可能沒套用 `Numbers=Monospaced`（`tnum`）。查 log 的 `fontspec` 替代與 OpenType warning，並看實際數字排版。
