---
title: hapi 指令一直不結束：--message-file - 卡住，或遠端 bash -s 安裝後 ssh 不退出
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, stdin, unbuffer, alias, ping-peer, spawn-peer, ssh, deploy]
---

# hapi 指令卡在 stdin

`hapi agy --help`、`hapi hub --help` 卡住是另一個原因：它們會直接啟動東西，見 [peer CLI 對照](peer-cli-0-35-command-changes.md)。

## `--message-file -` 收不到 heredoc

症狀：`hapi ping-peer <id> --message-file - --json <<'EOF' … EOF` 跑了兩個多小時沒結束，輸出是空的，對方也沒收到。`spawn-peer` 相同。

原因：shell 設定裡有 `alias hapi='unbuffer .../hapi'`，agent 的 Bash tool 也會載入。`unbuffer`（沒加 `-p`）把 stdin 換成 pty，heredoc 或 pipe 的內容送不到 hapi，它就一直等 EOF。

- 判斷：`type hapi`；卡住時用 `lsof -p <pid>` 看 fd 0 是不是 `/dev/ttysNNN`、有沒有 TCP 連線。
- 做法：用絕對路徑、`command hapi` 或 `\hapi` 繞過 alias；或先寫成檔案，用 `--message-file <path> </dev/null`。

## `ssh host bash -s` 安裝完不退出

症狀：`printf '%s\n' "$script" | ssh host bash -s` 超過十分鐘不結束，遠端其實已是新版，也沒有還在跑的 `curl`。

原因：腳本裡的 `hapi --version` 會讀 stdin，把 `bash -s` 剩餘的腳本吃掉。

- 改成 `"$INSTALL_DIR/hapi" --version </dev/null`。
- 只殺卡住的本機 `ssh` 與部署腳本，不要對 `--started-by runner` 的程序送 TERM。
- 遠端已是目標版本就不要重裝：多台主機以 NFS 共用 binary 時，重複寫入會再觸發其他機器的 version handoff。

私人細節：用 `qmd.sh --private` 搜尋「HAPI Runner 各機特例」。
