---
title: 無頭 Chromium 截圖：--screenshot 卡到逾時、沒有圖檔
scope: tools/browser
status: active
updated: 2026-12-29
tags: [chromium, brave, headless, screenshot, playwright, sse, macOS]
---

# 無頭 Chromium 截圖卡到逾時

- **頁面有 SSE 長連線時，`--screenshot` 會卡到逾時，沒有圖檔。** 沒有 SSE 的本機預覽頁搭配 `--virtual-time-budget` 也卡過。加 `--virtual-time-budget`、`--timeout` 或換 `--user-data-dir` 都沒用。改用專案 `node_modules` 裡的 Node 版 Playwright 開頁面，等目標元素出現再截圖。
- Brave 正在執行時，即使另給 `--user-data-dir`，兩種 headless 旗標都曾卡到逾時、沒有截圖，先用 Chromium（`/Applications/Chromium.app`，156 可用）。Brave 的 CDP 控制見 [Brave CDP](../brave/cdp-remote-control.md)。
- Linux 沒有 `chromium`、`google-chrome` 時看 `ls ~/.cache/ms-playwright/`，可能已有 `chromium-<版本>/chrome-linux64/chrome`。實測的 Ubuntu 主機上沒有 `--no-sandbox` 會失敗；只用它開自己的頁面。

私人細節：用 qmd.sh --private 搜尋「無頭渲染 Chromium」
