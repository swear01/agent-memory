---
title: 計畫性重開後自動續跑 HAPI session
scope: tools/hapi
status: active
created: 2026-12-06
updated: 2026-12-11
tags: [hapi, reboot, resume, maintenance]
---

# 計畫性重開後自動續跑 HAPI session

- Runner 開機後不會自己恢復被重開打斷的 session：`runner.state.json.resume-processes.json` 的紀錄綁 `bootId`，換了 boot 就不算。被打斷的 session 在 hub 上是 `active:false`，但 `lifecycleState` 還停在 `running`。
- 做法（2026-12-06 部署在 athena、cthulhu、valkyrie、mazu）：`/usr/local/sbin/hapi-reboot-resume`。
  - `snapshot`：重開前，從 hub `/api/sessions` 篩出本機 `machineId` 且 `active` 的 session（2026-12-07 起閒置的也記），每筆標 `busy`（`thinking` 或 `backgroundTaskCount>0`），寫到 `/var/lib/hapi-reboot-resume/sessions.json`。檔案會一起記下 bootId 和 `takenAt`。
  - `resume`：由 `hapi-reboot-resume.service` 執行（system unit，`User=swear01`，`ConditionPathExists` 指向 snapshot 檔）。會先等 hub 和本機 runner 都 `running`，最多等 90 分鐘，再逐一處理：`busy` 的用 `hapi ping-peer <id> --wake --message-file` 送續跑提示；閒置的只送 `POST /api/sessions/<id>/resume`（空 body），把程序帶回來，不送訊息、不開新的一輪。沒有 `busy` 欄位的舊 snapshot 一律當 busy。執行前先把 snapshot 改名成 `.done-*`，所以只會試一次。snapshot 和現在是同一個 boot，或已經超過 6 小時，就不送提示。
  - `list`：只列出符合條件的 session，不寫檔。
  - Hub/token/HAPI_HOME 都從 `/var/tmp/hapi-runner/runner.env` 讀。Hub 在 mazu 上，所以 mazu 重開時其他台也連不到 hub；`snapshot` 在動手前跑一次，重開前能連到 hub 再跑一次覆蓋，連不到就保留第一次的結果。
- 驗證：在 athena 開一個 haiku 測試 session，讓它在背景 sleep 時 SIGKILL 掉，假造舊 bootId 後跑 `resume`。session 被叫醒，收到提示後檢查狀態並重跑被中斷的步驟。另外用空 snapshot 實際 `systemctl start` 過這個 unit，確認以 swear01 執行成功。
- 測試時踩到的坑：`hapi spawn-peer --dir` 必須在 runner 的 workspace roots 內（例如 `<home>/...`），`/var/tmp` 會被拒。`pgrep -f "<session-id>"` 在 `ssh host '...'` 裡會連自己的 `bash -c` 一起匹配到，殺程序前要把 pattern 寫成 `[h]api-session-id` 這種寫法。
- 2026-12-07 改版原因：當天重開後 athena 三個、cthulhu 一個閒置 session 沒回來，使用者要閒置的也拉回來。改版後在 athena 用 haiku 測試 session 驗過兩條路徑（SIGKILL、假造舊 bootId 後跑 `resume`）：閒置的回到 `active:true` 且沒有新訊息；busy 的收到提示。舊版備份在各機 `/var/lib/hapi-reboot-resume/hapi-reboot-resume.pre-idle-20261207`。
- 事後找「被重開打斷的 session」不要用 hub 的 `activeAt` 篩時間：它不是最後心跳，長時間活著的 session 會停在好幾天前（cthulhu 那個因此漏掉）。改看該機 `machineId`、`active:false` 且 `lifecycleState` 不是 `archived`，再用 `$HAPI_HOME/logs/` 裡關機當下還在寫的 session log 對照。
- 部署要 root：檔案在 `/usr/local/sbin`，`swear01` 沒有 sudo，用 SSH alias `su_<host>`（`swear02`，免密碼 sudo）`sudo install`。
- 各機 `/tmp` 是 tmpfs，重開就清空；session 留在 `/tmp` 的 trace、build 產物不會回來。
- 主機重開後沒回來、要把 session 換到另一台繼續：見 [[tools/hapi/session-machine-migration]]。
- 相關：[[machines/hapi-fleet/ubuntu-gpu-maintenance-plan]]、[[tools/hapi/peer-cli-0-35-command-changes]]。
