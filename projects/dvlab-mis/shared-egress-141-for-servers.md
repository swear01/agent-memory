---
title: DVLab 伺服器按需改走共用出口 140.112.171.141
scope: projects/dvlab-mis
status: active
updated: 2026-12-09
---

實驗室伺服器平常各自出口（zeus .138、mazu .145），需要對方白名單認得的共用 IP 時，改用「來源位址」切換，不改預設路由。

- 機制：Zyxel policy 1 的來源群組含 `DVLab_SHARED_EGRESS_141`（192.168.1.240–249），命中就走 wan1 並 SNAT 成 .141。這段位址不在 DHCP pool（.33–.232）也沒有靜態綁定，並已列入 lan1 IP/MAC binding 的豁免。架構細節見 [[ikev2-vpn-dual-mode-and-windows-client]]。
- 位址分配：.240 = zeus（OpenVPN 用戶端的 SNAT 位址，同時可供 zeus 本機程式使用）。.241–.249 未分配；每台主機拿一個，不要共用同一個位址。
- 主機端要做兩件事（需 root，用管理員帳號）：加次要位址 `ip addr replace 192.168.1.24x/24 dev <lan-if>`（zeus 的做法是獨立 systemd oneshot unit，不動 netplan），以及 `arp_announce=2`，否則 Zyxel 的 `arp reply restricted` 可能在 ARP 快取過期後擋掉。
- 使用方式（一般帳號即可）：讓程式把來源綁到次要位址，例如 `curl --interface 192.168.1.24x ...`、`ssh -b 192.168.1.24x ...`（git 經 SSH 時用 `GIT_SSH_COMMAND="ssh -b ..."`）。不能指定來源位址的程式，需要另外在該主機架一個把對外來源綁到次要位址的 proxy；這個做法尚未實作。
- 2026-12-09 實測（zeus）：`curl --interface 192.168.1.240 https://api.ipify.org` 10/10 為 .141；不指定為 10/10 .138；mazu 不受影響仍為 .145。
- 未驗證：.241–.249 尚未在其他主機實際配置；zeus 重開機後次要位址與 NAT 是否自動恢復只做過 unit 靜態檢查。
- 代價：內網任何主機自行設成 .240–.249 就不受 IP/MAC binding 管制且出口為 .141。
