---
title: Grok Build 自動喚醒的那一輪，HAPI 不會回報給上層 session
scope: tools/hapi
status: active
created: 2026-12-13
updated: 2026-12-13
tags: [hapi, grok, cursor, acp, receipt, ping_peer, background-task, auto-wake]
---

# Grok Build 自動喚醒的那一輪，HAPI 不會回報給上層 session

**症狀**：Claude 用 `ping_peer` 把工作交給 Grok Build 引擎的 peer（grok flavor，或 2026-12-08 後的 cursor flavor）。Peer 推完 PR、掛背景監看後就結束這一輪，回一句「有結果再繼續」。上層收到這句之後，也結束自己這一輪等通知。背景工作跑完，Grok 自己醒來處理完，但上層永遠沒收到，兩邊一起停住。Hub 上這個 peer 也可能一直顯示 `thinking: true`。

**原因**（tiann/hapi#2930）：
- Hub 的 receipt 在 peer 第一次結束這一輪時就送出並結案（`markDelivered` + `untrack`）。之後的輪次沒有人監看。
- Grok 自動喚醒的那一輪不經過 HAPI 的 `session/prompt`，也不送 `state_update`。HAPI 的 ACP backend 只用 `state_update` 判斷 thinking，所以這一輪沒有 `ready` 標記，thinking 也不會更新。

**ACP 實測**（`grok 2.0.x`，直接跑 `~/.grok/bin/agent acp`，2026-12-13）：自動喚醒的那一輪會送出：
- 開始：`_x.ai/task_completed`，接著 `_x.ai/queue/changed`，帶 `runningPromptId: "remote-turn-…"`、`runningKind: "prompt"`；`_x.ai/sessions/changed` 的 `activity` 變成 `working`。
- 結束：`_x.ai/session_notification`，`update.sessionUpdate: "turn_completed"`，`prompt_id` 是 `task-completed-…`；`_x.ai/queue/changed` 不帶 `runningPromptId`；`activity` 變成 `idle`。
- 不會送 `_x.ai/session/prompt_complete`。這個通知只在 client 自己送出的 prompt 結束時出現。
- 背景工作開始時會送 `_x.ai/task_backgrounded`。

**還沒修好前的做法**：上層收到「等結果再繼續」這種半成品回覆時，不要當成完成。自己在背景等，或過一段時間再查一次。交代 Grok 時寫明：用有時間上限的單一指令等到最終結果，再回覆。另見 [[cursor-peer-foreground-pr-watcher-hang]]。

**修法方向**：
- CLI：用 `AcpSdkBackend` 的 extension handler 接上述 `_x.ai/*` 通知，對應到 thinking、`ready` 和 background task snapshot。agy 的 reactive wakeup 是現成範例。
- Hub：receipt 送出後，peer 自己再跑完一輪、而且之後沒有新的 user prompt 時，補送一則後續回覆。
