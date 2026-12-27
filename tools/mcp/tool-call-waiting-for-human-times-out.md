---
title: MCP 工具等人核准時，用戶端先逾時
scope: tools/mcp
status: active
updated: 2026-12-28
tags: [mcp, timeout, approval, claude-code, pi, CLAUDE_CODE_MCP_TOOL_IDLE_TIMEOUT]
---

# MCP 工具等人核准時，用戶端先逾時

症狀：工具會等使用者按核准，但按下時 agent 已收不到結果，**動作仍照樣執行**。Claude Code 的訊息是：

`MCP server "…" tool "…" sent no response or progress for 300s; aborting.`

- Claude Code：預設 300 秒沒有回應或進度就中止。在該 server 的 MCP 設定加 `timeout`（毫秒），或設 `CLAUDE_CODE_MCP_TOOL_IDLE_TIMEOUT`（0 為停用）。
- Pi：文件寫 MCP 請求預設 60 秒，要另外調高（未實測）。
- 中間的 HTTP 用戶端與 stdio 橋接也有自己的期限，約 5 分鐘就斷，要一起改。
- 逾時後先查動作是否已執行，不要直接重試不可逆的動作。
- 已驗證：設好後放 7 分鐘才按核准，Claude 與橋接都收到結果。
