---
title: "npm 11 全域安裝後原生模組不能用：install scripts 被跳過"
scope: tools/node
status: active
updated: 2026-12-28
tags: [npm, install-scripts, allow-scripts, node-pty, esbuild, EEXIST]
---

# npm 11 全域安裝後原生模組不能用：install scripts 被跳過

- 症狀：`npm install -g` 成功結束，只印 `npm warn install-scripts`，但 `node-pty`、`koffi`、`esbuild`、`node-llama-cpp`、`playwright-chromium` 等沒有建置，執行時才失敗。
- 原因：npm 11 預設跳過 install scripts。
- 做法：照警告列出的名單，只允許信任的套件重跑：`npm install -g --allow-scripts=<pkg,...> <pkgs>`。

私人細節：用 qmd.sh --private 搜尋「例行套件升級」
