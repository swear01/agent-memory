---
title: NIS 主機上 earlyoom 卡在啟動，systemd-oomd 拖慢 SSH 登入
scope: tools/systemd
status: active
updated: 2026-12-28
tags: [earlyoom, systemd-oomd, nis, nss, DynamicUser, oom]
---

# NIS 主機上 earlyoom 與 systemd-oomd 卡住

## earlyoom 看似 active，其實沒在工作

**症狀：** `systemctl restart earlyoom` 等 90 秒逾時，行程名稱停在 `(earlyoom)`，但 `systemctl is-active` 仍顯示 active。安裝時還可能握著 `/etc/.pwd.lock`，讓其他套件的 `groupadd` 報 `cannot lock /etc/group`；用 `lslocks` 可看到持有者是 `(earlyoom)`。

**原因：** Ubuntu 的 unit 同時用 `DynamicUser=true` 和 `PrivateNetwork=true`。systemd 在 exec 前分配動態使用者要查 NSS；`nsswitch.conf` 的 passwd 含 `nis` 時會連本機 rpcbind（port 111），在空的 network namespace 裡永遠沒有回應。

**做法：** 寫 `/etc/systemd/system/earlyoom.service.d/nis.conf`：

```ini
[Service]
DynamicUser=no
```

然後 `systemctl daemon-reload`、`systemctl kill -s KILL earlyoom`、`systemctl restart earlyoom`。在 NIS 主機新裝 earlyoom，要先放好這個檔案再安裝。已經卡住的安裝，修好後跑 `dpkg --configure -a`。

daemon-reload 可能影響執行中的容器，先看 [Docker 的 swap 限制](../docker/swap-limit-lost-after-daemon-reload.md)。

**檢查：** `/proc/$(systemctl show -p MainPID --value earlyoom)/cmdline` 是 `/usr/bin/earlyoom ...`，journal 有 `mem avail:`。剛重啟的幾秒內看到 `(earlyoom)` 屬正常。

## SSH 登入要等約兩分鐘

**原因：** `user@.service` 對 `systemd-oomd.service` 有 Wants 和 After。NSS 把 `systemd` 排在最後時，oomd 啟動也會卡住（推論與上面同因，未用 strace 確認），每個新的 user manager 都要等它 90 秒逾時。

**做法：** 只 `disable` 沒用，Wants 仍會拉起它。已改用 earlyoom 時，`apt-get remove systemd-oomd`，再 `systemctl mask systemd-oomd.service systemd-oomd.socket`，避免桌面 meta-package 又裝回來。

私人細節：用 `qmd.sh --private` 搜尋「user-slice 上限 earlyoom」。
