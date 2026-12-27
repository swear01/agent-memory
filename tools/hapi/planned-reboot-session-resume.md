---
title: 主機計畫性重開後恢復 HAPI session
scope: tools/hapi
status: active
created: 2026-12-06
updated: 2026-12-28
tags: [hapi, reboot, resume, maintenance]
---

# 主機計畫性重開後恢復 HAPI session

- **Runner 開機後不會自己恢復被打斷的 session。** `runner.state.json.resume-processes.json` 的紀錄綁 `bootId`，換了 boot 就不算。被打斷的 session 在 hub 上是 `active:false`，但 `lifecycleState` 還停在 `running`。
- **重開前先存清單。** 從 hub `/api/sessions` 篩出本機 `machineId` 且 `active` 的 session，記下 bootId、時間，以及是否忙碌（`thinking` 或 `backgroundTaskCount>0`）。hub 就在這台時，重開後才查會太晚。
- **重開後等 hub 和本機 runner 都 `running` 再處理。** 忙碌的用 `hapi ping-peer <id> --wake --message-file <f>` 送續跑提示；閒置的只送 `POST /api/sessions/<id>/resume`（空 body），程序會回來，不會開新的一輪。
- 自動化時限制只試一次，並檢查 bootId 真的變了、清單沒有過期，避免重送提示。
- **事後找被打斷的 session，不要用 `activeAt` 篩時間。** 它不是最後心跳，長時間活著的 session 會停在好幾天前。改看該機 `machineId`、`active:false` 且 `lifecycleState` 不是 `archived`，再對照 `$HAPI_HOME/logs/` 裡關機當下還在寫的 session log。
- `hapi spawn-peer --dir` 必須在 runner 的 workspace roots 內，其他路徑會被拒。

主機沒回來、要換到另一台繼續：見 [搬 session](session-machine-migration.md)。指令差異見 [peer CLI 對照](peer-cli-0-35-command-changes.md)。

私人細節：用 `qmd.sh --private` 搜尋「計畫性重開」。
