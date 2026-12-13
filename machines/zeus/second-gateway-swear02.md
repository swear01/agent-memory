---
title: Zeus 第二個 Gateway（swear02, 35002）與跨帳號操作
scope: machines/zeus
status: active
updated: 2026-12-13
---

- Zeus 有兩個 gateway：`swear01`（35001）與 `swear02`（35002）。`~swear02` 是 NFS 且 0700，swear01 沒有 sudo，一般 ssh 改不到。
- `swear02` 的 HAPI runner **有**註冊在 mazu hub，machineId `aa6fb76d-ca35-46c1-aaea-42a5b1c04d06`（host `zeus`、homeDir `~swear02`）；`spawn_peer` 用這個 id 或 `machine: "zeus"` 就能開 session，不需要 sudo 或 docker。
- **hub DB 在 `/var/tmp/hapi-hub/hapi.db`，不是 `~/.hapi/hapi.db`。** 後者是 NFS 上的舊檔（119 筆舊 session、machine_id 全空、只有 10 台機器），照它判斷會得到「zeus 沒註冊」的錯誤結論。`HAPI_HOME=/var/tmp/hapi-mazu` 是 mazu runner 的家，裡面沒有 hub DB。
- 可行的跨帳號做法：zeus 的 `swear01` 在 `docker` group，用 `docker run --user 1075:1076 -v ~swear02:~swear02` 以該 uid 讀寫；重啟服務則用 `docker run --rm --privileged --pid=host -v /:/host alpine nsenter -t 1 -m -u -i -n -p -- su - swear02 -c 'XDG_RUNTIME_DIR=/run/user/1075 DBUS_SESSION_BUS_ADDRESS=unix:path=/run/user/1075/bus systemctl --user restart deepseek-gateway.service'`。
- **renderer 的 `--home` 必須是真實絕對路徑。** 用容器把家目錄掛在 `/h`（容器掛載點） 再 `--home /h`，會把 `${HOME}` 相對值（`oauth.auth-dir`）寫成 `/h/.config/deepseek-gateway/auth`；gateway 啟動時 `mkdir /h` 失敗，`Restart=always` 讓它進入每 2 秒重啟的迴圈。掛載點要跟真實家目錄一致。
- 失敗表徵：`ss -ltn` 沒有 35002、`ps` 沒有 cli-proxy-api；`journalctl --user -u deepseek-gateway` 顯示 `code=exited, status=0/SUCCESS` 反覆 auto-restart，`~/.local/log/deepseek-gateway.log` 內有 `failed to create auth directory ...: permission denied`。
