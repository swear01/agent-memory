---
title: HAPI Runner 交接、重啟與舊 session 的程序查證
scope: tools/hapi
project: hapi
status: active
confidence: high
created: 2026-08-18
updated: 2026-12-25
tags:
  - hapi
  - supervisors
  - deployments
  - sessions
  - cleanup
---

## 重啟與升級

- **Runner 收到專案路徑，Codex 卻在家目錄。** 先比對 runner 的 spawn 日誌、HAPI 子程序與 Codex 的實際 cwd，再讀取兩者及 PM2 保存的 `HAPI_INVOKED_CWD`。PM2 留下的舊值會被採用：編譯版 [spawnHappyCLI](https://github.com/swear01/hapi/blob/v0.37.3.9/cli/src/utils/spawnHappyCLI.ts#L268-L283) 沒有用指定 cwd 覆寫它，`getInvokedCwd()` 優先採用繼承的絕對路徑。用固定在專案目錄的測試程序，移除該變數後呼叫此函式即可對照。重啟前檢查 PM2 保存的環境，避免把 session 變數帶進 runner。修正時驗證編譯版會讓指定路徑優先，並保留符號連結的邏輯路徑。
- **Supervisor 重啟可能誤停 child。** 只重啟主 runner。確認已載入 Linux systemd `KillMode=process`、Mac launchd `AbandonProcessGroup=true`、PM2 `treekill=false`。先收現有 session PID 與 start time，重啟後逐一比對。Windows 另核對 Scheduled Task 的 ownership。
- **`Runner already running with matching version` 進入 restart loop。** 用 supervisor PID、state PID、實際 exe／argv、控制埠區分 duplicate runner 與 reboot 後的 PID reuse。只在確定 split ownership 時，停主 `runner start-sync`（不含 `--started-by runner`）再交回 supervisor。不相干的 PID 即使出現在 state 也要保留。停 supervisor 後，移開確認過期的 state 與文字 PID lock，再驗主 PID、`NRestarts`、Hub 與 child。修好 runner 不會復活中斷的 verifier。在 mazu 換 NFS 共享 binary 後（0.36.7.3），cthulhu、valkyrie、athena 曾進入此 loop；三台都要查 MainPID 是否等於 state PID。修法：停 supervisor，只對該機 `runner.state.json` 裡的 PID 送 TERM，再啟動 supervisor。 PM2 上的樣子是 `hapi` 重啟數暴增、離開碼全是 0：binary 更新後 runner 自己接手並脫離 PM2，PM2 重開的每一份都發現已有 runner 而退出。預防：在 PM2 wrapper 加 `export HAPI_DISABLE_VERSION_HANDOFF=1`，用不屬於 runner 的 detached 腳本執行 `pm2 restart hapi --no-treekill`，再查 `runner.state.json` 的 `startedWithVersionHandoffDisabled` 為 true、runner 只有一個、原 session PID 都在。之後換 binary 不會自動生效，要自己重啟（`hapi-ctl.sh update` 已包含）；下一次升級後要再查重啟數沒有暴增。
- **HTTP 200 或 `--version` 正常，live Hub 還是舊版。** NFS 共享 binary 只發布一次。檢查 `/proc/<pid>/exe`、Web asset、schema 與 SQLite `quick_check`。DB 用 SQLite online backup；沒有 CLI 時用 Python `sqlite3.Connection.backup`，再查 `user_version`。升級腳本用 `set -o pipefail` 並限制健康探測時間。遠端 `hapi --version` 要避免讀到部署腳本的 stdin（見 [stdin 問題](remote-install-stdin-hang.md)）。
- **Windows offer 顯示 `started`，升級仍未完成。** 核對正式 source generation、SHA-256、live PID／version 與父程序。mtime handoff 可能讓新版脫離 Scheduled Task；核對 exact state PID 後才交回原 Task。重建 artifact cache 要保留完整 fingerprint、`hub/dist`、`web/dist` 與 pinned tunwg；ensureCliArtifact 在 cache lookup 前仍會查 tunwg。用臨時 source Hub 時，完成後只移除本次 drop-in，並保留 DB 與 env。

## Session 恢復與清理

- **Hub 顯示 inactive。** `active=false` 可能是斷線而非 archived。重開後用 `activeAt`、`metadata.lifecycleState` 的 running／idle、實際機器與最近訊息查受影響者。等機器重連，避開自己的 session、已封存或空白聊天。名稱列表可能截斷，要用 API 取得完整範圍核對。只依授權 resume。
- **Resume 回 success，但工作還沒繼續。** resume 回傳的實際 session ID 可能因合併而改變，以它為準。需要繼續工作時另送附唯一 `localId` 的訊息。驗證 Hub 連線、message 回讀、`hapi runner list` 的 hostPid 與實際輸出。重開 NIS master 故障時見 [Ubuntu／NIS 恢復](../../machines/hapi-fleet/ubuntu-upgrade-recovery-runbook.md)。`urllib` 使用預設 UA 曾被公開 edge 拒絕，先核實可靠的 Hub 路徑。
- **清理被斷開的程序。** 核對 machine 與 session，先備份 Hub DB。群組刪除前逐條讀回已 archive 的結果。單一程序終止先走 Hub 和 runner lifecycle；只有已證明斷線並核對 exact PID 時，才考慮最後的 TERM。見 [退出查證](session-lifecycle-exit-confirmation.md)。
- **新版本正確，仍有舊 session 使用 runtime。** 原子替換後，舊 Linux 程序的 exe 可能為 `(deleted)` 或 `.nfs*`。用 exe／cwd／fd／maps 查實際持有者，覆蓋不足時保留。0.30.x 曾可在授權下對已驗證 idle 的 session 用 process-only `stop-peer`；0.35 已移除，應等原程序自己 inactive，再以新版 resume。舊 runtime 未確認無持有者前不可刪，盤點時也別執行舊 inode。

## 掛載跨 turn 的巡檢

Linux agent 的 foreground command 結束後，`nohup … &` 啟動的 `hapi job run` wrapper 與 sleep 曾一併消失，Hub 卻仍顯示 running，heartbeat 不再增加。只對已授權跨 turn 的持久監控，以 `setsid -f` 啟動一個記錄自己 PID 並 `exec hapi job run …` 的 shell，重導 stdin／stdout／stderr。啟動 shell 結束後，另查 wrapper 與 child 的 PID／PGID／SID，以及同一 job run ID 與 heartbeat。單次看見 running 不足以證明程序存活。

若觀測逾時，先重查；只有同一 run 的實際程序群完全不在時，才用 `hapi job clear … --expected-run-id <id>` 清過期掛載。再查該 key 已清，啟動唯一替代，核對 detached 程序與新 run。背景續醒僅在使用者已要求時啟用。

Mac 權限與 Claude exit 126 見 [mac-tcc-signing-exit-126.md](mac-tcc-signing-exit-126.md)。
