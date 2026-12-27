---
title: "長時間工作的腳本：執行中被改、殺不乾淨、PID 是假的、關掉 session 後停在兩步之間、systemd-run --user"
scope: tools/shell
status: active
updated: 2026-12-28
tags: [bash, timeout, process-group, setsid, stdout, NFS, waiter]
---

# 長時間工作的腳本

## 執行中的腳本被別的 agent 用同名覆寫

- 共用目錄上，別的 agent 可能用同樣檔名覆寫你的腳本，症狀是突然 `local: can only be used in a function` 或參數錯位。腳本名和 run 目錄都加自己的 session 標記。

## 殺掉 wrapper 的 process group，工具還活著

- 原因：`timeout` 預設把自己移到新的 process group，所以 `kill -- -<外層 PGID>` 不包含它底下的工具。
- 用 `ps -eo pid,pgid,sid,etime,args` 配合 session ID，或 `/proc/<pid>/cwd`，找出屬於這個工作的程序，列出各自的 PGID 逐組停。停完重查，要看到工具本身消失。
- 有些工具（例如 Innovus）可能不理會 SIGTERM，等幾秒後改用 SIGKILL。

## 記下的 PID 或 PGID 不代表工作在跑

- 非互動 ssh 沒有工具的 PATH，`nohup timeout … tool` 立刻失敗，記下的是已死的 PID。啟動約 30 秒後，要在 log 看到工具自己的開頭訊息才算數。
- 記下的可能是 ssh 那層 shell，或已交棒給下一段的 chain 腳本；它正常結束會被誤報成工作死掉。等工具自己的結束字樣或專用標記檔。

## 關掉 agent session 後，流程停在兩步之間

- 症狀：長工具跑完了，後面的評分或匯出沒有執行，也沒有錯誤訊息。
- 原因：串接腳本的 stdout 仍接著那個 session 的終端機。終端機消失後，下一個 `echo` 寫入失敗，`set -e` 就結束整條流程。工具自己寫 log 檔，所以看起來正常。
- 啟動時外層腳本也要全部重導：`setsid nohup ./chain.sh >chain.log 2>&1 </dev/null &`。
- 關 session 前查 `ls -l /proc/<pid>/fd/1`，目標應是檔案，不是 `/dev/pts/*` 或 pipe。
- 每一步寫含 exit code 的 marker 檔，等待端同時等成功和失敗。接手時用 mtime 分清楚 marker 是這次還是舊的。

## 用 `systemd-run --user` 讓工作活過 session

- 暫時單元不會繼承互動 shell 的環境。明確傳入需要的變數，至少 `PATH`、`LANG`。會呼叫 HAPI CLI 時也要傳 `HAPI_API_URL`，否則 `hapi ping-peer` 改連預設位址，報 `connect ECONNREFUSED 127.0.0.1:3006`。
- 同一台有名稱互為前綴的多套服務時（例如 `job` 與 `jobb`），清理腳本裡 `mount | grep <路徑>` 的路徑要加結尾斜線，否則會卸載另一套的掛載。

uutils 的 `tail -3 a b` 會報 `unexpected argument '-3'`，寫 `tail -n 3`。

相關：[遠端脫離啟動](../ssh/detached-remote-job-launch.md)、[uutils timeout 留下孫行程](../processes/uutils-timeout-kill-orphans-grandchildren.md)、[等待條件寫錯](../../global/pitfalls/wait-condition-fires-early-or-never.md)
