---
title: 直接開 hub SQLite 會讓 HAPI hub 崩潰（database is locked）
scope: tools/hapi
project: hapi
tool: hapi
status: active
confidence: high
created: 2026-09-11
updated: 2026-12-28
tags:
  - hapi
  - hub
  - sqlite
  - readonly
  - incident
---

# 現象

在 hub 執行中用 `bun:sqlite` 以 `readonly: true` 直接開 `hapi.db` 讀 sessions/messages 時，hub service 會以 `SQLiteError: database is locked`（exit code 1）結束，曾發生兩次。systemd 依 `Restart=always` 重新拉起。崩潰時間正對應直接讀 DB 的時點。

# 教訓與做法

- 查 hub 資料用 [HTTP API](hub-read-only-api.md)。
- `readonly: true` 不代表安全：WAL 模式下 reader 仍需要 `-shm` 檔與共享鎖；hub 端若取不到鎖，會當成致命錯誤往上拋，而不是重試。
- 若真的非得看 DB，只能在 hub 停止時讀，或先做線上備份再讀複本，絕不在 hub 執行中用 `bun:sqlite` 直接開正式檔。
- 線上備份的做法：用 Python `sqlite3.Connection.backup`（`pages=500`）備份 `hapi.db`，hub 運行中未崩潰。適合部署前備份。
- 不要在長 SSH session 上對同檔做 `cp -a`：4.8 GiB 的複本曾讓 Hub 重啟流程卡住約 18 小時，舊 hub PID 一直沒換掉。
- `messages` 表的 payload 以 zstd blob 儲存，要用 `Bun.zstdDecompressSync` 解出；`gunzip`、`inflate`、`brotli` 都會失敗（header `28 b5 2f fd`）。
- `hapi inspect-peer <id>` 對「自己這個 runner 上、由 runner 啟動」的 session 可能回 `Session not found`；同一台機器上另一個用戶端（peer）建立的 session 則可正常 inspect。

私人細節：用 `qmd.sh --private` 搜尋「Hub DB」。
