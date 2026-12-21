---
title: TikZ 考試卷圖表大小、走線重疊與目視檢查陷阱
scope: tools/latex
tool: pdflatex
status: active
created: 2026-12-21
updated: 2026-12-21
tags:
  - latex
  - tikz
  - pdf
  - exam-layout
  - basictex
---

# TikZ 考試卷圖表大小、走線重疊與目視檢查陷阱

在 BasicTeX 環境以 `pdflatex` + 原生 TikZ 製作含邏輯電路、狀態機、樹覆蓋與圖論的列印考卷時，常見「編譯 0 error、0 Overfull，但印出來圖很小、走線穿過標籤或節點、留白怪異」的問題。

## 根因與正確做法

1. **圖表縮太小、沒填滿欄寬**
   - 症狀：把多個 `scale=0.64–0.72` 的 TikZ 圖塞進窄 `minipage`，為了硬壓頁數犧牲可讀性，結果圖縮成一團浮在大量空白裡。
   - 做法：不要硬壓頁數去縮圖；改以足夠頁數（例如每頁 2 題）搭配**填滿配置欄寬／列寬**的座標與 `scale`（或 `resizebox`），並把寬電路／雙 FSM 獨立成整列與文字／表格對齊。
2. **走線穿過閘體、文字或進入錯誤埠**
   - 症狀：直接連節點中心或隨手寫 `|-`/`-|`，造成線穿過其他節點、蓋掉輸入標籤，或從邏輯閘底部／頂部而非左右埠進出。
   - 做法：
     - 統一用正交走線（orthogonal Manhattan routing），輸入進 `.west`、輸出出 `.east`，多輸入以 `[yshift=±4..6pt]` 分埠。
     - 節點設 `minimum width`、`minimum height` 與 `fill=white` 容納標籤。
     - 分支點明確畫接點圓點（`\fill (coord) circle (1.5pt);`），線段標籤加 `fill=white, inner sep=1pt`。
3. **BasicTeX 套件可用性**
   - 本機 BasicTeX 2026 實測缺少 `enumitem.sty` 與 `circuitikz.sty`，改用 `enumerate`。
   - **但有內建 `tikzlibrarycircuits.logic.US`（`shapes.gates.logic.US`）**，不需要 `circuitikz` 就能直接畫標準 IEEE/US 邏輯閘符號（NAND/NOR/INV/AND/OR）與 DAGON 視覺化 Pattern Graphs。
   - 不確定時先以 `kpsewhich <pkg>.sty` 確認。
4. **表格文字要水平＋垂直置中**
   - 不要用 `\\[4pt]`、`\\[10pt]` 拉高表格列高（只在儲存格下方補白，會讓數字偏上）；改用 `\renewcommand{\arraystretch}{1.28..1.75}`。
5. **只看編譯 log 不夠**
   - 即使 `pdflatex` 顯示 0 errors、0 `Overfull \hbox`，仍可能出現圖表重疊與比例失衡。
   - 驗證：編譯兩次後執行 `pdftoppm -png -r 140..150 <file>.pdf <dir>/page`（多頁可再 `montage` 成總覽圖），**實際開圖目視檢查每一頁**，最後清掉 `.aux`/`.log`。
6. **出題／詳解防呆**
   - 可用 Python 驗算真值表／矩陣／可達性，並以 `codex exec --skip-git-repo-check -s read-only` 與 `claude -p` 做交叉審題（可抓出邏輯錯誤、難度不足與書寫空間不夠）。
   - 實測常見出錯點：ESPRESSO 的 sequential `REDUCE` 必須**每縮一顆 cube 就立刻更新 $G$**（與 `REDUCE GASP` 對原始 $G$ 不同）；圖著色 `.type fr` PLA 的 onset 必須用 **one-hot**（如 `10000 1`），用 `1---- 1` 會與相鄰邊 offset `11--- 0` 直接矛盾。
