---
title: TikZ 考試卷圖表大小、走線重疊與目視檢查陷阱
scope: tools/latex
tool: pdflatex
status: active
created: 2026-12-21
updated: 2026-12-22
tags:
  - latex
  - tikz
  - pdf
  - exam-layout
  - basictex
---

# TikZ 考試卷圖表大小、走線重疊與目視檢查陷阱

情境：在 BasicTeX 以 `pdflatex` + 原生 TikZ 製作列印考卷（邏輯電路、狀態機、樹覆蓋、圖論）。症狀：編譯 0 error、0 `Overfull \hbox`，但印出來圖很小、走線穿過標籤或節點、留白怪異。

## 圖表太小、沒填滿欄寬

- 症狀：多個 `scale=0.64–0.72` 的 TikZ 圖塞進窄 `minipage`，為了壓頁數而縮圖，圖縮成一團浮在大量空白裡。
- 做法：不要為了壓頁數而縮圖。改用足夠頁數（例如每頁 2 題），用填滿欄寬的座標與 `scale`（或 `resizebox`）。寬電路或雙 FSM 獨立成整列，與文字或表格對齊。

## 走線穿過閘體、標籤或錯誤埠

- 症狀：直接連節點中心，或隨手寫 `|-`／`-|`，線穿過其他節點、蓋掉輸入標籤，或從閘的底部或頂部進出。
- 做法：
  - 用正交走線（Manhattan routing）：輸入進 `.west`，輸出出 `.east`。多輸入用 `[yshift=±4..6pt]` 分埠。
  - 節點設 `minimum width`、`minimum height` 與 `fill=white` 以容納標籤。
  - 分支點明確畫接點圓點（`\fill (coord) circle (1.5pt);`）。線段標籤加 `fill=white, inner sep=1pt`。

## BasicTeX 缺套件

- 症狀：本機 BasicTeX 2026 缺 `enumitem.sty` 與 `circuitikz.sty`。
- 做法：列表改用 `enumerate`。不需要 `circuitikz`：內建 `tikzlibrarycircuits.logic.US`（`shapes.gates.logic.US`）可直接畫標準 US 邏輯閘（NAND/NOR/INV/AND/OR），也能畫 DAGON 的 Pattern Graphs。
- 不確定時用 `kpsewhich <pkg>.sty` 確認。

## 表格文字沒有垂直置中

- 症狀：用 `\\[4pt]`、`\\[10pt]` 拉高列高，只會在儲存格下方補白，數字偏上。
- 做法：用 `\renewcommand{\arraystretch}{1.28..1.75}`。

## 驗證

- 只看編譯 log 不夠。編譯兩次後執行 `pdftoppm -png -r 140..150 <file>.pdf <dir>/page`（多頁可用 `montage` 合成總覽圖）。
- 實際打開圖逐頁目視檢查，最後清掉 `.aux`、`.log`。

## 出題與詳解防呆

- 用 Python 驗算真值表、矩陣與可達性。
- 交叉審題：`codex exec --skip-git-repo-check -s read-only` 與 `claude -p`，可抓出邏輯錯誤、難度不足與書寫空間不夠。
- 已知出錯點：
  - ESPRESSO 的 sequential `REDUCE` 每縮一顆 cube 就必須立刻更新 $G$，與 `REDUCE GASP` 對原始 $G$ 的做法不同。
  - 圖著色 `.type fr` PLA 的 onset 必須用 one-hot（例如 `10000 1`）。用 `1---- 1` 會與相鄰邊的 offset `11--- 0` 直接矛盾。
