---
title: 從本機紀錄統計各 agent（Claude、Codex、agy、Cursor）的 token 用量
scope: tools/llm
status: active
confidence: medium
created: 2026-11-21
updated: 2026-12-28
tags: [token, usage, codex, antigravity, claude-code, cache-read]
---

用 output tokens 比較工作量：input 大多是 prompt cache 讀取（Claude 約 95%、Codex 約 97%），總量會被放大。找「額度被誰用掉」見 [額度突然漲很快](quota-spike-attribution.md)。

- **Claude Code**：`~/.claude/projects/<cwd>/**/*.jsonl`（含 `<session>/subagents/`）的 `message.usage`，以 `(message.id, requestId)` 去重。stream-json 的加總陷阱見 [花費帳本](../claude-code/stream-usage-and-cost-ledger.md)。
- **Antigravity CLI（agy）**：`~/.gemini/antigravity-cli/conversations/*.db`（SQLite，用 `mode=ro` 開）。`gen_metadata.data` 是 protobuf，由兩筆呼叫反推：欄位 1 → 4 是 usage，其中 2 = 未快取 input、5 = 快取 input、3 = output（= 9 thinking + 10 可見）；1 → 19 是模型名。沒有逐筆時間，用 `.db` 的 mtime 歸段。
- **Cursor Agent**：`~/.cursor/chats/<hash>/<id>/store.db` 內有 JSON 片段 `"inputTokens"`、`"outputTokens"`。

經 HAPI 在遠端機器跑的 session，本機沒有紀錄。

## Codex 的重複計算

CLI 0.145.0 實測，用同一個檔內相鄰 `info.total_token_usage` 的差（不是加總 `last_token_usage`），再照下面修正，與 `ccusage` 逐欄位相同：

- **子 agent 的 rollout 會重播父 session 開頭的事件**，曾多算數千萬 token。只對 `session_meta` 的 `source` 含 `subagent` 的子檔，跳過與父檔 `total_token_usage` 完全相同的開頭；父檔不要跳。子檔可能有兩筆 `session_meta`，第一筆才是 `subagent`。
- 模型依最近一筆 `turn_context.payload.model` 歸屬，session 中途可能換模型。

## HAPI Codex 多執行緒用量

子 agent 的內層事件也可能標成 `scope_role=parent`。依外層 `agent-run-trace.agentId` 或主線 `thread_id` 分組，每組取最後一筆 `token_count.info.total` 再加總。獨立 HAPI peer 和外部模型另計。

`hapi.usage.v1` 且 `inputTokenSemantics=includes-cache` 時，未快取輸入為 `inputTokens - cachedInputTokens`。壓縮事件可能只把摘要估算量寫入 `last.totalTokens`，直接累加會高估。
