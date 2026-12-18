---
title: Antigravity 呼叫 browser subagent 須傳 Model flash 才會使用內建瀏覽器
scope: tools/antigravity
tool: Antigravity App built-in browser subagent
status: active
confidence: high
evidence: >-
  2026-12-18 於 macOS Antigravity App v2.41.1 實測比對：省略 Model（inherit）會切到
  mcp_chrome_devtools_* 並報 CHROME_CONNECTION_FAILED；明確傳 Model: "flash" 則正常啟用內建
  webview_browser 分頁。
created: 2026-12-18
updated: 2026-12-18
tags:
  - antigravity
  - browser
  - subagent
  - webview-browser
  - chrome-connection-failed
  - flash
---

# Antigravity 呼叫 `browser` subagent 須傳 `Model: "flash"`

## 觸發情境

在 Antigravity App 中呼叫 `invoke_subagent(TypeName="browser")` 時，若省略 `Model`（預設 `inherit`，主模型為非 flash 模型）或在 prompt 中提及外接 Chrome，subagent 會報錯 `CHROME_CONNECTION_FAILED`（找不到 Chrome 的 `DevToolsActivePort`），未能打開 Antigravity 內建瀏覽器分頁。

## 根因與對應做法

- **根因（v2.41.1 實測）**：`browser` subagent 在 `Model: "flash"` 下使用內建 `webview_browser` 後端；改用 `inherit`（非 flash 模型）時會載入 `mcp_chrome_devtools_*` 工具並嘗試連外接 Google Chrome，因此在只裝 Brave 或未開 Chrome 遠端偵錯的機器上直接報 `CHROME_CONNECTION_FAILED`。
- **正確做法**：
  1. 呼叫 `invoke_subagent(TypeName="browser")` 時一律明確傳入 `Model: "flash"`（除非使用者明確指定其他模型）。
  2. Prompt 不要寫「in Chrome」等指向外接瀏覽器的字眼，直接描述要在內建瀏覽器開啟與互動的頁面與完成條件。
  3. 若遇登入頁，請使用者直接在 Antigravity 內建瀏覽器分頁登入，之後用 `send_message` 續用同一個 subagent `conversationId`，不要開新 subagent。

## 例外與版本備註

- 此行為驗證於 macOS Antigravity App `v2.41.1`；若未來新版 Antigravity 讓所有模型都預設綁定 `webview_browser`，再重新驗證並更新本筆記。
