---
title: "Claude Code 2.x 主 log 沒有 isSidechain 行：subagent 用 meta.json 對回 Agent call，與 HAPI local mode 缺口"
scope: tools/claude-code
tags: [claude-code, subagent, sidechain, hapi, parentToolUseId]
status: active
updated: 2026-12-28
---

# Claude Code 2.x subagent transcript 佈局

實測 2.1.302。subagent 在 `<claude-projects>/<dir>/<sessionId>/subagents/agent-<agentId>.jsonl`：

- 行上有 `isSidechain:true`、`agentId`，但**沒有 parent tool_use id**；root 是 `type:user`、`parentUuid:null`、content 為 prompt 字串。
- 同名 `agent-<agentId>.meta.json` 的 `toolUseId` 就是母 `Agent` tool_use id（`toolu_…`），另有 `agentType`、`description`、`spawnDepth`、`requestShape`。spawn 時就建立，執行中也能對應；之後會被整檔改寫。
- subagent 檔內只有 `user`/`assistant`/`attachment` 與 `api-request*` 類型，沒有 `summary` / `ai-title`。

SDK / `claude -p --output-format stream-json --verbose` 路徑不同：前景與背景 subagent 的訊息都帶 `parent_tool_use_id`；背景 subagent 沒有 prompt root，但有 `system task_started {task_id, tool_use_id}`。

## HAPI 影響

- Remote（SDK）模式：`sdkToLogConverter` 自 #1175（v0.24.0）起轉成 `parentToolUseId`，web `tracer.ts` 以此分組。#1904 回報者用 0.23.4，才會 hub 裡 0 筆 `parentToolUseId`。
- Local 模式：`cli/src/claude/utils/sessionScanner.ts` 原本只讀主 log，subagent 活動完全沒送到 hub。修法（PR tiann/hapi#2091）：掃 `subagents/agent-*.jsonl`，從 meta.json 補 `parentToolUseId`，啟動時既有 subagent 檔視為已處理。

相關：`tools/hapi/agy-effective-model-composer-chips.md`。
