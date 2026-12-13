---
title: Cursor peer 前景執行 Grok watch_pr.py，PR 有結果後仍卡住
scope: tool
status: active
created: 2026-12-13
updated: 2026-12-13
tags: [cursor, hapi, spawn_peer, github-pr-review-loop, grok, watch_pr]
---

# Cursor peer 前景執行 Grok watch_pr.py 會卡到 PR 合併或關閉

**症狀**：HAPI 派出去的 Cursor peer 開好 PR、觸發 review 後，`inspect_peer` 一直顯示 `thinking: true`，最後訊息停在「等審查／CI 有結果再繼續」。但 `gh pr checks` 全部通過，bot review 也早就貼出結果了。2026-12-13 遇到的這次空等了約 90 分鐘。

**原因**：Cursor 自己在 home 底下找到 Grok 內建的
`~/.grok/bundled/skills/long-running-background-tasks/watch_pr.py`（沒有任何 skill 指向它），然後用前景 shell 執行。這支腳本每輸出一行 stdout 就代表一個喚醒事件，只有 PR 被合併、關閉，或 `--max-hours`（預設 10 小時）逾時才會結束。Cursor 的 shell tool 要等指令結束才會回來，所以 review 意見出來了也看不到。

**處理**：
1. 用 `ps -eo pid,etime,args | grep watch_pr` 找出 PID，`kill` 它。這通常也會讓 peer 那一輪對話結束（變成 idle）。
2. 用 `ping_peer`、`deliveryMode: queue` 補一則訊息，附上目前 PR 狀態（CI 結果、review 意見數），並要求它改用單次 `gh pr view` / `gh pr checks` 查狀態。peer 已經 idle 時用 `steer` 會被拒絕。

**預防**：派 PR 工作給 Cursor 時，在交代內容裡寫明「不要在前景執行 `watch_pr.py` 或任何會等到 PR 合併才結束的監看程式；用單次 `gh` 查詢」。

**驗證**：kill 之後 `ps -p <pid>` 已經沒有這個程序，`inspect_peer` 顯示 peer 不再停在監看指令上，而且會接著處理 review 意見。
