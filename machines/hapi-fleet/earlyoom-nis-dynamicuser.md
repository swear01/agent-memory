---
title: earlyoom 與 NIS DynamicUser 啟動問題，以及 systemd-oomd 的 NIS 卡住
scope: machines/hapi-fleet
tags: [earlyoom, systemd, nis, oom, fleet, swap]
status: active
created: 2026-11-04
updated: 2026-12-22
---

# earlyoom 與 NIS 啟動問題

記憶體上限的 user-slice 設定與 Docker swap 問題另見 [[user-slice-memory-limit]] 與 [[docker-memswap-daemon-reload]]。

## earlyoom 與 NIS

經使用者同意，用 `su_<host>` + `sudo -n` 在 valkyrie、cthulhu、mazu、zeus 裝 earlyoom，並停用 systemd-oomd。起因是 valkyrie 記憶體耗盡整台卡死，systemd-oomd 沒擋住。

- 設定 `/etc/default/earlyoom`：`-m 5 -s 100 -r 3600`；`--avoid` sshd、systemd*、dockerd、containerd*、tailscaled、hapi、Xorg；`--prefer` abc、gpuls*、dc_shell*、genus*。五台的 `--prefer` 都另含 `innovus.*`（comm 為 `innovus`、`innovus_`），門檻仍為 5%。
- 改 `/etc/default/earlyoom` 後只需 `systemctl restart earlyoom`，不用 daemon-reload；重啟後幾秒內顯示 `(earlyoom)` 屬正常。修改前的備份為 `/etc/default/earlyoom.bak-20261221-innovus`。
- 坑：valkyrie、cthulhu、mazu 的 `/etc/nsswitch.conf` 的 passwd 那行是 `files nis sss systemd`。Ubuntu 的 earlyoom unit 用 `DynamicUser=true` 加 `PrivateNetwork=true`。systemd 在 exec 前分配動態使用者時會查 NSS，NIS 要連本機 rpcbind（port 111），但在空的 network namespace 裡 SYN 永遠沒回應，行程一直停在 `(earlyoom)`，`systemctl restart` 要等 90 秒逾時。`systemctl is-active` 仍顯示 active，容易誤判。
- 解法：drop-in `/etc/systemd/system/earlyoom.service.d/nis.conf` 寫 `[Service]` `DynamicUser=no`，`daemon-reload` 後 `systemctl kill -s KILL earlyoom` 再 restart。zeus 用原版 unit（`DynamicUser=true`）正常運作；zeus 是 NIS server，passwd 那行也已含 `nis`，重啟 earlyoom 前先確認不會卡住。
- 驗證：`/proc/$(systemctl show -p MainPID --value earlyoom)/cmdline` 要是 `/usr/bin/earlyoom ...`，journal 有 `mem avail:` 行。

## systemd-oomd 與 NIS

- 新發現：`user@.service` 對 `systemd-oomd.service` 有 Wants+After。NSS 把 `systemd` 放最後時，oomd 啟動也會卡住（推論同為 sandbox 內查 NIS，未用 strace 確認），每個新 user manager 要等 oomd 90 秒逾時，SSH 登入約 2 分鐘（Athena 實測）。只 `disable` 不夠，因為 Wants 仍會把它拉起來。
- 處理（使用者同意）：athena、mazu、cthulhu、valkyrie 都 `apt-get remove systemd-oomd`（只移除它本身；gnome-settings-daemon、ubuntu-desktop 只是 Recommends），並保留 `systemctl mask systemd-oomd.service systemd-oomd.socket`，防止日後 desktop meta-package 又裝回來。zeus 本來就沒裝這個套件。

## utux 鎖案例（NIS 主機裝 earlyoom 的教訓）

- utux（有 NIS）曾在套件同步時新裝 earlyoom，結果同樣卡在 `(earlyoom)`，而且握著 `/etc/.pwd.lock` 不放，導致其他套件的 `groupadd` 報 `cannot lock /etc/group`（glances postinst exit 82）。用 `lslocks` 可以看到是 `(earlyoom)` 持有鎖。
- 套用同一個 drop-in，並移除＋mask systemd-oomd 後，`dpkg --configure -a` 就恢復正常。
- 往後在 NIS 主機裝 earlyoom，要先放好 drop-in 再安裝。
