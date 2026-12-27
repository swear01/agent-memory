---
title: HAPI 派工到底成功了沒：thinking=false、ready 都不算，看原生回合結果
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, remit, ready, thinking, stopReason, turn_context, steered, usage-limit]
---

# HAPI 派工到底成功了沒

回覆通知的判讀見 [自動回覆與 receipt](codex-peer-reply-protocol.md)。

## 查一次派工的結果

- **`thinking=false` 或 `ready` 不代表成功。** 有些 launcher 失敗後也送 ready。Codex 看該輪的 `event_msg/task_complete` 與 `error.codex_error_info`。
- **實際用了哪個模型**：讀同一輪的 `turn_context`。全域設定和 worker 自述都不可靠（曾自述 Sol/high，實際兩輪都是 Luna/medium）。
- **用量用完**：留下 `lifecycleState=running`、`thinking=false` 和用量警告。額度重置後先查工作樹與背景副作用，再續跑同一個 session；有多個 worker 時逐一核對。
- 被 provider 誤判擋下時，走它的申訴流程，不要自動重試或換 provider 繞過。
- 背景工作回 Jobs 的 HTTP 404：核對 live Hub／CLI 是否支援。0.29.0.6 維護版曾移除 Jobs 的 CLI/API，卻留著舊資料表。

## 改這段程式時

- **各 agent 的結束事件**：保留 ACP `stopReason`、Claude result 的 `subtype/is_error`。ACP prompt 被拒時，先排空輸出再發 error。Cursor 和 Codex 先排除重試與過期的回合。Pi 要等整個 agent settlement，`turn_end` 可能只是內部的工具迴圈。agy 等 child close 與送出佇列排空。
- **訊息邊界**：同一批 `MessageQueue2` 消費的訊息共用 `invokedAt`；之後才被消費的普通訊息才是下一個邊界。還沒 invoked 的列和同輪 `steered` 的訊息不截斷原 remit。Schema v27 用 `messages-consumed.steered` 保存；晚到的 steer ACK 只補欄位，保留第一次的 `invokedAt`。
- **Pi 的 `streamSnapshot: true`**：依 nested `data.id` 在整個分頁視窗保留最新文字與第一次的位置。
