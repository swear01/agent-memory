---
title: Grok Build 自動喚醒的那一輪，HAPI 不會回報給上層 session
scope: tools/hapi
status: active
created: 2026-12-13
updated: 2026-12-28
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

**做法（CLI 不含 #2933 時）**：上層不要把「等結果再繼續」當成完成，自己在背景等，或過一段時間再查。交代 Grok 時寫明：用有時間上限的單一指令等到最終結果，再回覆。另見 [Cursor peer 的前景 PR 監看卡住](../cursor/cursor-peer-foreground-pr-watcher-hang.md)。

**修法**：
- CLI，tiann/hapi#2933（2026-12-28 查核時未合併；維護版 v0.37.5.2 起已帶）：`cli/src/agent/backends/acp/grokSelfTurns.ts` 接 `_x.ai/queue/changed`（`runningPromptId`）和 `turn_completed`，讓自動喚醒的那一輪也會更新 thinking、送 `ready`。
- Hub，tiann/hapi#2932（已合併）：receipt 送出後，peer 之後每次結束一輪都會重新掃一次 transcript。如果回覆變了，就補送一則 follow-up。只在上層還在跑時送，不會喚醒已停的上層，所以上層停掉的話，要自己用 `inspect_peer` 查。
- 只有 Hub 這半：自動喚醒的那一輪沒有 `ready`，不會觸發 follow-up，上面的做法仍要用。

**剩下的缺口**：含 #2933 時，自動喚醒那一輪若中途失敗，仍會送 `ready`，上層可能收到半截回覆。重要結果用 `inspect_peer` 核對。

**直接使用也會遇到**（2026-12-14 掃 Hub transcript，版本不含 #2933）：覺得 Grok「莫名其妙停下來」，主要原因就是這個問題，不需要有上層 session 才會發生。
- 掃到的 12 輪自動喚醒都沒有 `ready`。
- 自動喚醒那一輪的最後回覆一直留在 HAPI 的 text buffer 裡。直到使用者送出下一則訊息，才以那則訊息的時間戳寫進 Hub，晚了 3 到 4 小時。
- 另一個原因在模型：使用者送出的 20 輪有 3 輪在 CI 或審查結束前就收尾，有的沒掛背景監看，不會被喚醒。
- 查法：用 `/cli/sessions/<id>/messages?afterSeq=` 取 transcript，找 Grok 自動喚醒的那一輪（reasoning 寫「received a system notification」，前面沒有 user 訊息），再看後面有沒有 `ready`。另外看 agent 訊息的時間是否和下一則 user 訊息相同。

私人細節：用 `qmd.sh --private` 搜尋「HAPI 維護版帶了哪些修正」。
