---
title: HAPI session 掛著的 job：封存後又被叫醒、換叫醒對象、過期掛載
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, job, wake-on-terminal, archive, handoff, setsid]
---

# HAPI session 掛著的 job

## 已封存的 session 又自己動起來

`--wake-on-terminal` 的工作結束時會喚醒啟動它的 session，封存狀態擋不住。封存或交接前：

1. 由接手的 session 另掛一個 job，等同一批 PID 或結果檔。**先做這步**，否則結果出來時沒有人會被叫醒。
2. 等舊 job 都結束再封存；或對舊 job 執行 `hapi job clear <key> --expected-run-id <id>`。這只移除 Hub 上的計量和叫醒，程序繼續跑。先用自己的測試 job 驗證當時版本的行為，清完核對原 PID 都還在。
3. 交接訊息寫明「被 job 喚醒時不要處理」。

自己主動停掉的等待 job 會以 `status=failed` 回報，不是新的故障。

## 掛載跨 turn 的巡檢

Linux agent 的 foreground command 結束後，`nohup … &` 啟動的 `hapi job run` wrapper 與 sleep 曾一併消失，Hub 卻仍顯示 running，heartbeat 不再增加。只對已授權跨 turn 的持久監控，以 `setsid -f` 啟動一個記錄自己 PID 並 `exec hapi job run …` 的 shell，重導 stdin／stdout／stderr。啟動 shell 結束後，另查 wrapper 與 child 的 PID／PGID／SID，以及同一 job run ID 與 heartbeat。單次看見 running 不足以證明程序存活。

若觀測逾時，先重查；只有同一 run 的實際程序群完全不在時，才用 `hapi job clear … --expected-run-id <id>` 清過期掛載。再查該 key 已清，啟動唯一替代，核對 detached 程序與新 run。背景續醒僅在使用者已要求時啟用。
