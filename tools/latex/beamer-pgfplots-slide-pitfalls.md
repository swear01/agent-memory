---
title: Beamer 與 pgfplots 簡報的常見陷阱
scope: tools/latex
status: active
updated: 2026-12-28
tags: [beamer, pgfplots, tikz, tectonic, speaker-notes]
---

## pgfplots 長條圖

- 上限留白寫 `enlarge y limits={upper,...}`，不是 `enlarge upper limits`。
- 拿長條高度對照數據：兩個 `\addplot` 的 `ybar` 曾把較大的值畫得較矮、x 軸標籤被裁掉（原因未查明）。

## TeX 語法

- `\note{... 30% ...}` 裡沒跳脫的 `%` 會吃掉後面的內容，要寫 `\%`。
- TikZ style 不要取名 `cap`。

## 編譯

- 系統 LuaLaTeX 缺 `luaotfload` 又不能裝套件時，單一執行檔的 Tectonic 可以編出含 Noto CJK 的 Beamer。
