---
title: HAPI 權限與提問的傳遞錯誤：拒絕變成允許、待批准消失、跳過當成同意
scope: tools/hapi
status: needs-review
updated: 2026-12-28
tags: [hapi, permissions, acp, protocol, question, agentState, zod, safety]
---

# HAPI 權限與提問的傳遞錯誤

## 拒絕了，請求卻照樣執行

- 有些 ACP 請求只提供允許選項。找不到 `reject_*` 就退回 `options[0]` 的 handler 會選到允許；拒絕時應回 `cancelled`。用只有 `allow_once` 的請求逐一測 `PermissionAdapter`、`AcpPermissionHandler`，以及 Grok、OpenCode、Copilot 的 handler。
- 自動核准 MCP 工具要用完整名稱，不可用子字串：`skill_lookup` 會放行別的 server 的 `dangerous_skill_lookup`。完整名稱含 client 前綴（OpenCode 是 `hapi_skill_lookup`），先從真實呼叫讀出。只憑 tool-call ID 也不行，它可以偽造。

## 待批准的請求不出現，或只剩最後一筆

症狀：log 有 `Ignoring invalid agentState value from ack`（issue #1781）。

- 原因：ACP 的 rawInput 與 rawOutput 都缺時，產生 `arguments: undefined`，經 JSON 就少了這個 key。Zod 4.4.3 的 `z.unknown()` 要求 key 存在，整份 agent state 失效（4.2.1 會通過，要用 lockfile 的版本重現）。下一筆更新從舊狀態建立，前面的 pending 就被覆蓋，backend 卻仍在等全部。
- 修法：`rawInput !== undefined ? rawInput : rawOutput ?? null`，保留明確的 null、false、0、空字串。五個橋接器都有同樣問題，共用 `cli/src/agent/utils.ts` 的 `deriveToolInput`。
- 測試要讓 state 與 ACK 經過 JSON 來回，再用 `AgentStateSchema` 驗證；記憶體假物件測不到。
- 這不是所有「批准卡住」的原因，也不要用自動批准繞過。

## API 回 `ok` 但效果不是你要的

- `POST /permissions/<id>/deny` 沒帶 `decision` 時，Codex 會中止整輪。只拒絕這一筆要送 `{"decision":"denied"}`。
- 用空 body 核准提問，在 Claude 等於關掉提問，hub 仍回 `ok`。沒有真正的答案時保持 pending。
- Claude 對不認得的 effort 只給警告。`null` 的 model／effort 各 agent 意義不同（Pi 關閉 thinking，shared Codex 拒絕 null model）。

## 提問

- 答案的鍵各 agent 不同：Claude Code 可能用問題文字，Codex request-user-input 用巢狀的穩定 ID，Cursor ACP 用問題與選項 ID。不要經過一個沒有型別的通用 map 轉換。
- Headless 或舊 adapter 自動產生的 `skipped` 不是使用者同意（`cursor-agent` 曾回 `questions skipped` 而 `is_error=false`）。要顯示為沒有回答或被擋住。
- 對應表略過問題文字為空的項目時，會丟掉使用者選的答案（合成案例）。缺欄位要明確處理，並測多題只答一部分。
