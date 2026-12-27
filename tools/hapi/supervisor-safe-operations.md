---
title: HAPI Runner 重啟與升級：matching version 重啟迴圈、誤停 session、升級後仍是舊版
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, runner, supervisor, systemd, launchd, pm2, windows, upgrade, cleanup]
---

# HAPI Runner 的重啟、升級與程序查證

其他症狀見 [Runner 症狀對照](runner-symptom-reference.md)。

## Runner 還活著嗎

- Hub 收到 alive 只更新記憶體（0.27.2.1）。資料庫的 `active_at`、`updated_at` 停住，不代表 runner 掛了。
- `runner_state.httpPort` 可能是舊值，Hub 走 socket.io，不用這個埠。`shutdownRequestedAt` 要和目前程序的啟動時間比，可能是上次留下的。

## 重啟

- **只重啟主 runner，不要停到 session。** 先確認 systemd `KillMode=process`、launchd `AbandonProcessGroup=true`、PM2 `treekill=false`；重啟前後比對 session 的 PID 與 start time。
- **`Runner already running with matching version` 重啟迴圈。** 除了重複的 runner，也可能是重開機後 PID 被重用。先停 supervisor，只對 `runner.state.json` 裡確認是主 `runner start-sync` 的 PID 送 TERM，移開過期的 state 與 lock，再啟動 supervisor。NFS 共用的 binary 更新後，共用它的每台都可能進入迴圈，都要查 MainPID 是否等於 state PID。
- **PM2 的 `hapi` 重啟數暴增、離開碼全是 0。** 同一件事：binary 更新後 runner 自己接手並脫離 PM2。預防：wrapper 加 `export HAPI_DISABLE_VERSION_HANDOFF=1`，用不屬於 runner 的 detached 腳本執行 `pm2 restart hapi --no-treekill`，再查 state 的 `startedWithVersionHandoffDisabled` 為 true。之後換 binary 要自己重啟。
- **Runner 收到專案路徑，Codex 卻在家目錄。** PM2 保存了舊的 `HAPI_INVOKED_CWD`，`getInvokedCwd()` 優先採用它，`spawnHappyCLI` 也沒覆寫（fork 0.37.3.9）。比對 runner 的 spawn 日誌與子程序的實際 cwd；重啟前清掉 PM2 保存的 session 變數。

## 升級

- **`--version` 正常，live Hub 還是舊版。** 查 `/proc/<pid>/exe`、Web asset 與 schema，不要只看 HTTP 200。NFS 共用的 binary 只發布一次。
- 升級前用 SQLite online backup 備份 DB，見 [hub SQLite lock](hub-sqlite-lock-crash.md)。遠端腳本卡住見 [stdin 卡住](command-hangs-on-stdin.md)。
- **Windows 顯示 `started`，升級仍未完成。** 核對 SHA-256、live PID／version 與父程序。新版可能脫離 Scheduled Task，核對 state PID 後才交回原 Task。
- 已開的 session 仍跑舊版，見 [升級後換版](session-restart-after-upgrade.md)。

## Session 恢復與清理

- `active=false` 可能是斷線而非封存。用 API 取完整清單，看 `metadata.lifecycleState`、機器與最近訊息；CLI 的名稱列表可能截斷。
- **Resume 回 success，工作卻沒繼續。** 實際 session ID 可能因合併而改變，以回傳的為準。要繼續工作得另送訊息，再看實際輸出。
- **刪除舊 runtime 前**，用 exe／cwd／fd／maps 查有沒有程序還在用（exe 會顯示 `(deleted)` 或 `.nfs*`）。無法確認就保留。

Mac 權限與 exit 126 見 [Mac 簽章與 TCC](mac-tcc-signing-exit-126.md)。

私人細節：用 `qmd.sh --private` 搜尋「HAPI Runner 各機特例」。
