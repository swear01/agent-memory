---
title: Cursor peer 前景執行 Grok watch_pr.py，PR 有結果後仍卡在 thinking
scope: tools/cursor
status: active
updated: 2026-12-28
tags: [cursor, hapi, spawn_peer, github-pr-review-loop, grok, watch_pr]
---

**原因**：Cursor 自己在 home 底下找到 Grok 內建的 `~/.grok/bundled/skills/long-running-background-tasks/watch_pr.py`（沒有任何 skill 指向它），用前景 shell 執行。它只有在 PR 被合併、關閉，或 `--max-hours`（預設 10 小時）逾時才會結束，所以 review 意見出來了 peer 也看不到。

**處理**：
1. 用 `ps -eo pid,etime,args | grep watch_pr` 找出 PID，`kill` 它。這通常也會讓 peer 那一輪結束（變成 idle）。
2. 用 `ping_peer`、`deliveryMode: queue` 補一則訊息，附上目前 PR 狀態。peer 已經 idle 時用 `steer` 會被拒絕。

**預防**：派 PR 工作給 Cursor 時，在交代內容裡點名「不要在前景執行 `watch_pr.py` 或任何會等到 PR 合併才結束的監看程式；用單次 `gh` 查詢」。
