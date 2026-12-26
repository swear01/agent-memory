---
title: Ubuntu release-upgrade recovery and failed units
scope: machines/hapi-fleet
project: hapi
status: active
confidence: high
created: 2026-08-23
updated: 2026-12-27
tags:
  - ubuntu
  - release-upgrade
  - ssh
  - recovery
  - failed-units
---

# Ubuntu 升級復原

- 一次只升一個支援中的 Ubuntu release，穩定維護別用 `do-release-upgrade -d`。先查 audit、pending reboot、NIS/NFS、GPU/DKMS、workload、SSHD socket 和 HAPI。Zeus 是唯一 NIS master，Mazu 是 Hub/Tunnel，分批保留本機備用入口。
- 重開後分開驗本機帳號、TCP/22、SSH handshake、中央公鑰／密碼、NIS、NFS、GPU、HAPI。SSH socket enabled 而 service disabled 可正常。連線逾時不能當成斷電。
- 若新 kernel 有 panic、mount root 失敗或 boot loop，先從 GRUB 退回 known-good kernel，保存 failed journal、initramfs、DKMS 和 dpkg 證據。Apt 交易修復不代表 post-reboot gate 通過。
- 沒有 BMC 的主機換 kernel 時，只試一次新版：`/etc/default/grub` 設 `GRUB_DEFAULT=saved` 和 `GRUB_CMDLINE_LINUX="panic=30"`，用 `grub-set-default` 固定舊版，執行 `update-grub`，重開前再 `grub-reboot '<submenu id>><新版 id>'`。panic 或斷電再開會回舊版，完全卡死仍要現場處理。開機後用 `uname -r` 確認，再把預設改回 `GRUB_DEFAULT=0`。
- Zeus 重開使用本機維護連線上的 `sudo /usr/local/sbin/zeus-safe-reboot`。先結束占用 `/apps` 和 `/home` 的工作。入口遇 busy／逾時／巢狀掛載會拒絕並還原掛載；直接 reboot 會繞過這些檢查。實機卸載與重開演練尚未執行。
- Zeus 曾把 Gaia 的共享 home 又從本機 re-export，讓 `home.mount` 和 `nfs-server.service` 循環。修法是停掉重複的 re-export。
- Home automount 曾被 DNS/NTP 的 mount namespace 過早觸發，改用 `_netdev,auto,nofail`。未接線的介面依驗證結果設為 optional。
- 救援憑證從私有 DVLab MIS 文件取用。
- NIS 與 SSSD 的登入問題另見 [NIS 與 SSSD 登入失敗](nis-sssd-login-failures.md)。

## 2026-11-12 原設定備份

- 各台的原設定備份在 `/var/backups/fleet-unit-fix-20261112/`，還原前要核對後續改動與證據。

## Ubuntu 26.04 重開後的常見 failed units

- `logrotate` 報 `duplicate log entry for /var/log/cloud-init*.log` 時，先核對 `cloud-init` 與 `cloud-init-base` 的兩份規則確實同內容。原修法只退役重複的 `cloud-init` 規則；沒有 cloud-init 的主機不適用。
- SSSD 延續寫 `sssd.log.1` 時，查 `/etc/logrotate.d/sssd-common` 的 postrotate PID 路徑是否仍為 `/var/run/sssd.pid`。已確認的實際 PID 檔是 `/run/sssd/sssd.pid`，錯誤被 `|| true` 吞掉。修正後送 HUP，並驗新 log 有收到內容。套件更新若出現 conffile 提示，重查這個修補。
- Cthulhu 若 `apport-autoreport` timeout 且 whoopsie 不運作，先核對 `/var/lib/apport/autoreport` 旗標是否符合使用者允許的回報設定。無授權時不要改成對外上傳。
- GDM 的舊 `user@` 或 scope 失敗，先確定另有健康的 greeter。若是 [systemd-oomd 舊延遲](earlyoom-nis-dynamicuser.md) 的殘留，修好原因後清 failed state 即可。
