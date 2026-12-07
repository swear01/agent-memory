---
title: 計畫性重開後自動續跑 HAPI session
scope: tools/hapi
status: active
created: 2026-12-06
updated: 2026-12-07
tags: [hapi, reboot, resume, maintenance]
---

# 計畫性重開後自動續跑 HAPI session

- Runner 開機後不會自己恢復被重開打斷的 session：`runner.state.json.resume-processes.json` 的紀錄綁 `bootId`，換了 boot 就不算。被打斷的 session 在 hub 上是 `active:false`，但 `lifecycleState` 還停在 `running`。
- 做法（2026-12-06 部署在 athena、cthulhu、valkyrie、mazu）：`/usr/local/sbin/hapi-reboot-resume`。
  - `snapshot`：重開前，從 hub `/api/sessions` 篩出本機 `machineId`、`active` 且 `thinking` 或 `backgroundTaskCount>0` 的 session，寫到 `/var/lib/hapi-reboot-resume/sessions.json`。檔案會一起記下 bootId 和 `takenAt`。
  - `resume`：由 `hapi-reboot-resume.service` 執行（system unit，`User=swear01`，`ConditionPathExists` 指向 snapshot 檔）。會先等 hub 和本機 runner 都 `running`，最多等 90 分鐘，再逐一 `hapi ping-peer <id> --wake --message-file` 送續跑提示。執行前先把 snapshot 改名成 `.done-*`，所以只會試一次。snapshot 和現在是同一個 boot，或已經超過 6 小時，就不送提示。
  - `list`：只列出符合條件的 session，不寫檔。
  - Hub/token/HAPI_HOME 都從 `/var/tmp/hapi-runner/runner.env` 讀。Hub 在 mazu 上，所以 mazu 重開時其他台也連不到 hub；`snapshot` 在動手前跑一次，重開前能連到 hub 再跑一次覆蓋，連不到就保留第一次的結果。
- 驗證：在 athena 開一個 haiku 測試 session，讓它在背景 sleep 時 SIGKILL 掉，假造舊 bootId 後跑 `resume`。session 被叫醒，收到提示後檢查狀態並重跑被中斷的步驟。另外用空 snapshot 實際 `systemctl start` 過這個 unit，確認以 swear01 執行成功。
- 測試時踩到的坑：`hapi spawn-peer --dir` 必須在 runner 的 workspace roots 內（例如 `<home>/...`），`/var/tmp` 會被拒。`pgrep -f "<session-id>"` 在 `ssh host '...'` 裡會連自己的 `bash -c` 一起匹配到，殺程序前要把 pattern 寫成 `[h]api-session-id` 這種寫法。
- 缺口（2026-12-07 重開後確認，腳本未改）：閒置的 session 不在 snapshot 裡，重開後留在 inactive。使用者要閒置的也拉回來。下次計畫性重開後，對每個重開前 `active` 但沒被續跑的 session 送 `POST /api/sessions/<id>/resume`（空 body）：只把程序帶回來，不送訊息、不開新的一輪。當天 athena 三個閒置 session 這樣恢復，回 `{"type":"success"}`，約 20 秒內 `active:true`。要改腳本的話：`snapshot` 記下所有 active session 並標 `busy`，`resume` 對 busy 的照舊 `ping-peer --wake`，其餘走上面的 resume API。
- 部署要 root：檔案在 `/usr/local/sbin`，`swear01` 沒有 sudo。
- 各機 `/tmp` 是 tmpfs，重開就清空；session 留在 `/tmp` 的 trace、build 產物不會回來。
- 相關：[[machines/hapi-fleet/ubuntu-gpu-maintenance-plan]]、[[tools/hapi/peer-cli-0-35-command-changes]]。
