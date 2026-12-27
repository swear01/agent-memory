---
title: ctexbeamer 繁中缺字：沒有 root 時改用 Noto Sans CJK TC
scope: tools/latex
status: active
updated: 2026-12-28
tags: [latex, ctex, beamer, tikz, cjk]
---

**症狀。** `ctexbeamer` 編譯成功，但 log 對「迴」「鑑」等繁體字報缺字，PDF 裡可能是空白。原因是 ctex 的 Fandol 字型缺字。

1. 系統已有 `/usr/share/fonts/opentype/noto/NotoSansCJK-*.ttc` 時，不必下載或 sudo。從 `.ttc` 抽出 TC 的 Regular、Bold，存成 `~/.local/share/fonts/` 下的 `.otf`。
2. document class 加 `fontset=none`，再用 `\setCJKmainfont`、`\setCJKsansfont` 指到這兩個檔。
3. 只改正文不夠：TikZ 圖裡的字仍是 Fandol，要另外定義 CJK 字型指令，套到 TikZ 與 pgfplots。

**確認。** `main.log` 裡沒有 `Missing character`，再用 `pdffonts` 看有沒有殘留 Fandol（圖裡的舊字型不一定會缺字）。
