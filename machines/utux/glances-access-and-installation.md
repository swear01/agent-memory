---
title: Utux 管理帳號、NFS 掛載與 Glances
scope: machines/utux dashboard monitoring
status: active
updated: 2026-12-27
---

- LAN 位址為 `192.168.1.205`（2026-12-11 起，原為 `.54`，見 [[zyxel-dhcp-reservation-change]]）。Glances 綁在這個位址。
- Mac 的 SSH alias `utux` 使用本地 `utux` 帳號，`sudo -n` 可用（`NOPASSWD: ALL`），不需要從 Vaultwarden 項目 `DVLab · utux 本地管理帳號` 注入密碼。
- mazu 與 athena（共用 home）可直接 `ssh utux`、`ssh inari`，使用專用金鑰 `~/.ssh/utux_admin_ed25519`，兩台皆 `sudo -n` 可用，不必經過 Mac。
- zeus 的 `swear02` 登入 utux 被拒時，先看 NFS 家目錄是否已掛載。缺少它就沒有 `authorized_keys`。`getent passwd swear02` 查得到，表示 NIS 正常，不是 NIS 的問題。
- 整個 `/home` 和 `/apps` 都掛 NAS（NFSv4.0），選項看 fstab，中央帳號用 NAS 家目錄。`swear02` 的 sudo 需要密碼；dashboard 收集程式也經由它 SSH 進 utux。
- 本機管理帳號 `utux` 的家目錄在 `/local-home/utux`。不可搬回 `/home`，否則 NFS 會蓋住登入金鑰。改掛 `/home` 前的 `swear01` 本機家目錄備份在 `/local-home/swear01`，刪除前先問使用者。
- 使用者不在 utux 跑商業 EDA。授權 port 會立即回 `No route to host`，同時間其他主機可連，不要當成掛載故障去修。
- utux 的 Minecraft 伺服器 `vault-hunters.service`（`/srv/minecraft/vault-hunters`）已於 2026-11-19 依使用者要求以 `disable --now` 停用，開機不會啟動。
- Glances `4.5.8` 位於 `/opt/glances-venv`。`glances-web.service` 已 enabled 且 active，只綁 LAN 位址的 `61208`。
- 乾淨的 Ubuntu 沒有 `curl`。Linux installer 的 self-test 因此印出空結果，但仍 exit 0。installer exit 0 不能當作服務成功的證明。
- Live overview 的 SSH enrichment 與 process age 尚無資料；filesystem fallback 可用。
- 遠端無 BMC。Wake-on-LAN 已開（netplan `90-wol.yaml`），尚未實測喚醒，也救不了開機卡住。換 kernel 用 [[machines/hapi-fleet/ubuntu-upgrade-recovery-runbook]] 的只試一次做法。
