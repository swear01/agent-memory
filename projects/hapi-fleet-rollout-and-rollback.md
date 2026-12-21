---
title: HAPI fork 機群交接、DB 遷移與 rollback
scope: projects/hapi-fleet-rollout-and-rollback
project: hapi
status: active
confidence: high
created: 2026-08-18
updated: 2026-12-22
tags: [hapi, fork, upstream, release, rollout]
---

# 機群交接、DB 遷移與 rollback

## 部署後的驗證

- 先核對 supervisor 與現行連線，備份 DB，逐機保存 active-session ID／PID／start time 基準。
- 部署後檢查 exact binary、Runner state 與 supervisor PID、Hub schema 與 `quick_check`，以及實際 served Web asset。
- 再用各目標 agent 的 model-list 或 disposable live canary 驗證。Runner online 只驗證 Runner。
- 版本透過 Hub `/api/machines` 的 `metadata.happyCliVersion` 讀回；session 的 machine ID 在 `.metadata.machineId`。
- 不可達的主機或未做 child canary 時，要單獨回報。

## NFS binary 與 supervisor handoff

- 換 NFS binary 可能讓多台 Runner 自行 handoff，留下 supervisor restart loop 或短暫消失的 `runner.state.json`。先同時重讀 state 與 supervisor。
- 確定 split ownership 時，依 supervisor runbook 只收掉已核對的 `hapi runner start-sync` state PID。確認沒有 `--started-by runner` 後，才由原 supervisor 接手。
- 保留 systemd `KillMode=process`、launchd `AbandonProcessGroup`、PM2 no-treekill 等 child-preserving 設定。
- Windows 也要驗 Scheduled Task 是否重新持有 runner。
- Retention 要從 live exe／maps／fd／cwd 驗證；NFS `.nfs*` 或只有部分 host 可查時保留。見 [supervisor 操作](../tools/hapi/supervisor-safe-operations.md)。

## 目標主機與 SSH

- `hapi-ctl.sh` 有 Mac 中心假設；曾在 Oracle 執行 `status mac` 而讀到 Oracle 的本地 binary。先證明目標 host 與 SSH TCP port 可達，再派給有連線的運維機。
- Ping、Tailscale ping、`ssh -G` 都不證明 SSH 或遠端部署成功。
- Windows 早年的 `hub-artifact` 升級路徑已退役。
- Windows Codex `invalid_configuration`：先看 Scheduled Task 的啟動 script 是否把 `HAPI_CODEX_APP_SERVER_BIN` 指到已刪除的版本資料夾。一般環境沒有該變數、CLI 在 PATH 正常時，也不能排除 task 內覆寫。
- Long-lived HAPI session 會保留舊 PATH。先從已存在的 WinGet 位置驗證，再決定是否重裝。

## DB 遷移與 stop/archive

- 舊版 fork schema 29 到官方 35 是單向遷移。真實 DB 副本 rehearsal 與正式升級都通過。正式升級約 6 分 20 秒，健康輪詢會先 timeout。
- 這次需補 `idx_messages_future_scheduled_queued`，回滾用升級前的 DB 備份。未來版本要先對副本重驗 migration、index 與 session count。
- 官方 v0.35.0 已移除舊 `stop-peer` 與 `/sessions/:id/stop`。要用舊 CLI 與舊 Hub 先做 idle-wait 與非封存的遷移，再切 Hub。
- Runner `stop-session` 的 SIGTERM cleanup 會封存，不能當成等價操作。
- 新 Hub archive endpoint 曾拒絕 inactive session。空白 row 的刪除屬另行授權。
- Process-only stop 要先送 `archive:false` RPC，取得 acknowledgment，並用回報的 raw PID 觀察退出。
- Hub lease 過期、`active:false`、CLI 不可達、PID identity 不明或只看到 session ID，都不能證明程序已退出；不確定時 fail closed。
- Terminal 已 active 的 fast path 需要 ack 之後的新 session-end。不要為了觀察而發送 SIGTERM。
- 參考：[session lifecycle exit confirmation](../tools/hapi/session-lifecycle-exit-confirmation.md)。

## 待送佇列與 archive 殘留

- 遷移有待送佇列的 HAPI session 時，先保全佇列與附件；讓同一 HAPI session 和原生對話由新版 runtime 接手；最後按原順序恢復確定尚未執行的項目。
- 不要為了清空佇列而先在舊 runtime 啟動工作。已被取走或投遞結果不明的項目，先核對 Hub 與原生執行紀錄，避免重複送出。
- 用 `POST /api/sessions/:id/archive` 遷移 idle 舊版 session（如 `pi`）時若回 `archive-cleanup-unconfirmed`，進程可能剛在 timeout 後退出。先查 `GET /api/sessions/:id` 與主機 `pgrep`；若已 `active:false` 且無殘留進程，直接 `POST /api/sessions/:id/resume` 即可接回新版 binary。
- 下次重啟 Mac runner 前，若有在跑的 Pi session，要先確認它的處境。這點未查證，可能撐不過 runner 重啟。
