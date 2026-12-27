---
title: 網頁終端機的多行連結，滑過去只有一行有底線
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [xterm, osc8, hyperlink, terminal, hapi]
---

先點開連結，看網址完不完整。兩種情況原因不同，不要只看底線就判斷網址被截斷。

- **網址完整**：是 OSC 8 超連結，程式在輸出裡附了完整 URI。xterm.js 6.0.0 的 `OscLinkProvider` 只回傳滑鼠所在那一行的範圍，所以只有外觀問題。[xterm.js #5812](https://github.com/xtermjs/xterm.js/pull/5812) 已修自動折行的情況，2026-12-09 時只在 `6.1.0-beta`。
- **網址只剩一行**：是 `@xterm/addon-web-links` 掃出來的連結，TUI 自己插入換行時每行各算一個。

程式自己換行、或把一個連結分成好幾段 OSC 8 輸出時，#5812 也修不到，見 [#4006](https://github.com/xtermjs/xterm.js/issues/4006)。升級或移植修正前，先確認看到的連結是哪一種換行。以上來自原始碼與上游紀錄，沒有重現。
