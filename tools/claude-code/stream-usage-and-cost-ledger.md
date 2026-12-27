---
title: Claude Code stream-json 花費帳本：逐則 usage 少算一半、--resume 的費用是累計值、多筆 result
scope: tools/claude-code
status: active
updated: 2026-12-28
tags: [claude-code, stream-json, usage, total_cost_usd, budget]
---

- **跨 `--resume` 的 `total_cost_usd` 與 `modelUsage` 是同一 session 的累計值**，採最後一筆，不能相加。
- 每筆 `result.usage` 則可以加總，包含同一程序內後續 background notification 的 result。加總後與最後的 `modelUsage` 核對。
- 從逐則 assistant 訊息加總 `usage`，帳本只有實際的一半左右，預算停用線沒有觸發：逐則的 `output_tokens` 是串流剛開始時的數字，不是最終值。沒有最終 result 的 run 用保守估算，並拿費用已知的真實 stream 紀錄回測，確認沒有低估。
- `output_tokens` 已包含 `thinking_tokens`，不能再加回去。
- 訂閱登入回傳的費用是 API 牌價估算，不是實際扣款。
- **同一程序可以因背景工作通知產生多筆 `type=result`。** 看到第一筆或 `stop_reason=end_turn` 就終止程序、凍結成果都太早。要結合程序退出、最新 result、背景工具狀態與最終交付物。
