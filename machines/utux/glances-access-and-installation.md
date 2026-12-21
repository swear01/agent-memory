---
title: Utux 本地管理帳號與 Glances 安裝驗證
scope: machines/utux dashboard monitoring
status: deployed and API verified 2026-10-28; reboot untested
updated: 2026-12-22
---

- LAN 位址為 `192.168.1.205`（2026-12-11 起，原為 `.54`，見 [[zyxel-dhcp-reservation-change]]）。Glances 綁在這個位址。
- Mac 的 SSH alias `utux` 使用本地 `utux` 帳號，`sudo -n` 可用（`NOPASSWD: ALL`），不需要從 Vaultwarden 項目 `DVLab · utux 本地管理帳號` 注入密碼。
- mazu 與 athena（共用 home）可直接 `ssh utux`、`ssh inari`，使用專用金鑰 `~/.ssh/utux_admin_ed25519`，兩台皆 `sudo -n` 可用，不必經過 Mac。
- zeus 的 `swear02` 登入 utux 被拒時，先看 NFS 家目錄是否已掛載。缺少它就沒有 `authorized_keys`。`getent passwd swear02` 查得到，表示 NIS 正常，不是 NIS 的問題。
- `swear02` 可登入 utux，因為 Gaia 的 NFS 匯出名單改為 `.205` 後，fstab 掛載 `192.168.1.200:/volume1/nfs-home/swear02`（`_netdev,nofail`，備份 `/etc/fstab.bak-20261221`）。sudo 需要密碼。dashboard 收集程式也經由這條路 SSH 進 utux。
- 不要直接把 NFS 整個掛到 `/home`：會蓋掉本機 `utux` 的登入金鑰與世界快照，以及 AIG Lab 於 2026-12-21 建立的本機 `swear01` 家目錄。要整個掛載時，先搬走 `utux` 家目錄，並與 AIG Lab 協調。
- utux 的 Minecraft 伺服器 `vault-hunters.service`（`/srv/minecraft/vault-hunters`）已於 2026-11-19 依使用者要求以 `disable --now` 停用，開機不會啟動。
- Glances `4.5.8` 位於 `/opt/glances-venv`。`glances-web.service` 已 enabled 且 active，只綁 LAN 位址的 `61208`。
- 乾淨的 Ubuntu 沒有 `curl`。Linux installer 的 self-test 因此印出空結果，但仍 exit 0。installer exit 0 不能當作服務成功的證明。
- Live overview 的 SSH enrichment 與 process age 尚無資料；filesystem fallback 可用。
- 整機重開機未測。service active／enabled 與 API 成功不能代替 reboot proof。
