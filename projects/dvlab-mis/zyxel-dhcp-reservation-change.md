---
title: 改 Zyxel DHCP 固定綁定（以 utux .54 → .205 為例）
scope: projects/dvlab-mis
project: dvlab-mis
status: applied 2026-12-11
updated: 2026-12-21
tags: [zyxel, dhcp, utux, network]
---

- 2026-12-11 依使用者要求把 utux（MAC `bc:fc:e7:3e:b7:41`）從 `192.168.1.54` 改到 `.205`，已 `write`。原本 `.54` 是刻意放在伺服器範圍外（`ip dhcp pool utux` 的說明為 `utux_nonproduction`），並不是漏了綁定。看到「沒有照順序」時，先查 `show running-config` 的 `ip dhcp pool`，不要直接推論為動態配發。
- 要改的地方：`ip dhcp pool utux` → `host 192.168.1.205`，以及 `address-object utux_minecraft_internal 192.168.1.205`。WAN2 .143 1:1 NAT、.142:25565 轉發、secure-policy 18/19 都引用這個物件，會跟著改。主機端要改的有 utux `glances-web.service` 的 `--bind`（備份在 `.bak-20261211`），以及 zeus `/opt/dvlab-dashboard/config.env` 的 `DVLAB_SERVERS`（以 su_zeus 修改，cron 每分鐘讀取）。
- 漏改的地方：Gaia 的 `nfs-home` NFS 匯出名單仍是 `.54`，utux 掛載得到 `access denied by server`，`vault-hunters-backup.service` 自 2026-12-12 起每天失敗。改主機 IP 時要一併查 `showmount -e 192.168.1.200`，並從該主機實際掛載一次。2026-12-21 已將該筆改為 `.205`，utux 可掛載。
- `allow-ssh`（secure-policy 3，目的 `dvlab_servers_internal` .199–.207）本身就有 `sourceip taiwan`，所以把機器放進這段不會擴大 SSH 的開放範圍。
- 坑：改了 pool 的 `host` 之後，`show ip dhcp binding` 已顯示新 IP，但 DHCP 服務仍然發舊位址，連刪掉用戶端租約重新 DISCOVER 也一樣。要到 `interface lan1` 下 `no ip dhcp-pool utux` 再 `ip dhcp-pool utux` 重新掛上才會生效。用戶端用 `systemd-run` 執行 `nmcli con down`、刪除 `/var/lib/NetworkManager/*eno2*.lease`、`nmcli con up`，這樣 SSH 斷線也能跑完。
- 在 running-config 驗證完成之後再 `write`。這台 V5.42 CLI 沒有 `show startup-config`，也不能 `more` 檔案；以 `dir /conf` 看 `startup-config.conf` 的時間戳對照 `show clock time`。逐行比對內容要走 Web 管理介面的匯出。
- 網管文件 `353 network setup manual(private)` 已用 Docs API `replaceAllText`（帶 `requiredRevisionId`）改成 .205，並已讀回確認。
