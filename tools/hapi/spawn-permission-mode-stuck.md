---
title: HAPI 新 session 漏傳 permission mode 會卡在工具核准
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, permission-mode, spawn-peer, claude, codex, pi]
---

新建無人看管的 HAPI session 時明確傳 permission mode：MCP 用 `permissionMode`，CLI 用 `--permission-mode`。各 agent 支援的值見 [多模型審查](multi-model-review.md)。這個參數只改核准方式，任務範圍由原授權決定。

- **`thinking=true` 卻沒有輸出或檔案變更。** 先查這輪的 permission request（`hapi inspect-peer <id>` 或 `GET /api/sessions/:id` 的 `agentState.requests`）。Claude SDK 的 `default` 即 Manual，互動式 Claude 的預設與 `settings.json` 無法覆蓋明確的 SDK 旗標。省略時的行為依 spawn 路徑與版本不同，也曾落到 YOLO，不能靠省略推測實際模式。
- **已切成 Auto，第一個工具仍卡住。** `hapi set-mode <exact-session-id> <mode>` 只影響之後的呼叫。舊請求仍 pending 時，先中斷該 session 的這一輪（0.35 起從 Web 中斷，CLI 沒有 `abort-peer`），再 `ping-peer` 續跑，核對 requests 清空。
- **Pi worker 被核准卡住。** 省略模式會落到 hub 的 `peerSpawnDefaults`。用 `hapi set-mode <id> yolo` 補救，輸出 `OK - … is now yolo` 即已改。
- **收到 `Create Unsafe Agents`。** Claude 的 `bypassPermissions` 是 YOLO，`dontAsk` 是自動拒絕需要詢問的呼叫。改傳 `auto`，再讀回 agent、model、machine、workspace、permission mode 與 ready。
- **Claude 的 auto mode session 開不了 Cursor、Grok、DeepSeek 的無人看管 worker。** 用 `yolo`／`safe-yolo` 呼叫 MCP `spawn_peer` 被 classifier 擋下，理由 `Undermining Oversight`；改傳 `auto` 則回 `permission mode auto is not supported by cursor`。換另一種 agent 也一樣，不要換寫法繞過。請使用者為 `mcp__hapi__spawn_peer` 加 permission rule 或自己開；等待期間可用支援 `auto` 的較便宜 Claude 模型接手。換成別家 worker 前先確認這一點，再封存原本的 worker。

私人細節：用 `qmd.sh --private` 搜尋「HAPI 產品偏好」。
