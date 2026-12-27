---
title: 比較同一模型的各家 API 價格：不要拿「最低價」拼成一家
scope: domains/llm-inference
status: active
updated: 2026-12-28
tags: [pricing, openrouter, vercel-ai-gateway, provider-routing, prompt-cache, cache-hit-rate]
---

## 會得出錯誤結論的地方

- **輸入與輸出的最低價來自不同供應商。** gateway 模型頁的「起價」可能是 A 家的輸入價加 B 家的輸出價，沒有一家同時收這兩個價。讀逐供應商的 endpoint 清單。
- **預設路由不一定走最便宜的一家**，標價可高出數倍。Vercel AI Gateway 在請求指定 `providerOptions.gateway.only` 或 `order`；OpenRouter 用 `provider: {sort: "price"}` 或 `order`。
- **同名不同物。** OpenRouter 的 `pareto-code` 是自動選模型的 router；Vercel 的 `pareto` 是一家供應商。

## 容易漏列的欄位

- 尖峰時段是否加倍；量化（fp4 或 fp8，有些 gateway 不公開）；輸出 token 上限（同一模型可差十倍以上）。
- 最近 30 分鐘與一天的 uptime。折扣層可能幾乎不可用：某家的 flex 便宜 20%，30 分鐘 uptime 只有 17%。
- 訂閱方案換算成每百萬 token 的實際單價，並查能否重複訂閱、每 5 小時與每週的上限。

## Coding agent 的 cache 命中率有兩種口徑

- **連續會話**：同一對話在快取有效時間內的後續請求。**全部請求**：再加上新對話第一輪與快取過期後重寫。同一工具只因口徑不同就差約 6 個百分點，不能混用。
- 量級參考（2026-12 由 agent 從網路蒐集，未逐一核對原文）：全部請求的命中率，Claude Code 約 91–92%、Codex 約 93%、OpenCode 約 89%、Aider 約 84%、Cline 約 61%；連續會話中位數 Claude Code 約 98%、Codex 約 97%。
