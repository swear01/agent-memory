---
title: DVLab 伺服器按需改走共用出口 140.112.171.141
scope: projects/dvlab-mis
status: active
updated: 2026-12-22
---

實驗室伺服器平常各自的出口是 zeus .138、mazu .145。需要對方白名單認得共用 IP 時，改用「來源位址」切換，不改預設路由。

## 機制

- Zyxel policy 1 的來源群組含 `DVLab_SHARED_EGRESS_141`（192.168.1.240–249）。命中的封包走 wan1，並 SNAT 成 .141。
- 這段位址不在 DHCP pool（.33–.232），也沒有靜態綁定，並已列入 lan1 IP/MAC binding 的豁免。架構細節見 [[ikev2-vpn-dual-mode-and-windows-client]]。
- 代價：內網任何主機若自行設成 .240–.249，就不受 IP/MAC binding 管制，出口為 .141。

## 位址分配

- .240 = zeus enp6s0（OpenVPN 用戶端的 SNAT 位址，zeus 本機程式也可使用）
- .241 = mazu eno2
- .242 = valkyrie eno1
- .243 = cthulhu enp6s0
- .244 = athena eno1
- .245–.249 尚未分配。
- 每台主機用自己的位址，不要共用。

## 主機端設定（需 root）

- 加次要位址：`ip addr replace 192.168.1.24x/24 dev <lan-if>`。做法是獨立的 systemd oneshot unit `dvlab-egress-alias.service`，不動 netplan。
- mazu、valkyrie、cthulhu、athena 用 NetworkManager，所以 unit 寫 `After=`／`PartOf=NetworkManager.service`。zeus 用 systemd-networkd。
- 同時設 `arp_announce=2`（`/etc/sysctl.d/60-dvlab-arp-announce.conf`）。否則 Zyxel 的 `arp reply restricted` 可能在 ARP 快取過期後擋掉。

## 使用方式（一般帳號即可）

- 讓程式把來源綁到次要位址：`curl --interface 192.168.1.24x ...`、`ssh -b 192.168.1.24x ...`。git 經 SSH 時用 `GIT_SSH_COMMAND="ssh -b ..."`。
- 不能指定來源位址的程式，要在該主機另外架一個把對外來源綁到次要位址的 proxy。這個做法尚未實作。
- `ip route get` 顯示的來源仍是主位址。
- 驗證：指定次要位址的 curl 出口應為 .141；不指定時仍為各自原出口。清掉 .1 的 ARP 快取後，用次要位址 ping .1 應該要通。

## 回滾（單台）

- `systemctl disable --now dvlab-egress-alias`，刪除該 unit 和 sysctl.d 檔，再 `sysctl -w net.ipv4.conf.<if>.arp_announce=0`。

## 未驗證

- 所有主機重開機後，次要位址與 NAT 是否會自動恢復，目前只做過 unit 的靜態檢查。

## OpenVPN 與 hairpin

- 已發布的 `DVLAB.ovpn` 有兩行 remote，順序固定：先 `140.112.171.141 443`，再 `192.168.1.201 1194`。
- Zyxel 不支援 NAT hairpin。從實驗室內網（含 Wi-Fi）連 .141:443 會被拒絕，用戶端會自動改連內網的 .201。

## 成員文件與 L2TP 手動設定

- HackMD 的「DVLab 連線 MTK 的方法」<https://hackmd.io/@DVLAB/B1_fXIUgXx>（noteId `_JIp_iwHTKS14VvReWq_rw`）：MTK 只收 .141，依位置分三種做法（主機用共用出口位址、實驗室 Wi-Fi 用 OpenVPN、外部任一 VPN）。「MTK 的連線位址與帳號」一行仍是 TODO，待計畫負責人提供。
- HackMD 的「DVLab VPN 安裝指南」<https://hackmd.io/@DVLAB/B1g4qXw4zg>（noteId `M0dOKCF-QUyqdJBxf5nnCg`）：OpenVPN 段說明免帳密、全通道走 .141、內網可用；2026-12-09 前的 `DVLAB.ovpn` 已失效。開頭提示說明三種 VPN 都是全通道，對外 IP 都是 .141。
- L2TP 手動設定（伺服器、類型、PSK、帳密）放在 mazu 發布目錄 `<remote-home>/dvlab-vpn/DVLab-L2TP-manual.txt`（root:admin 664，一般成員可讀）。
- 公開安裝指南的 L2TP 表格不含 PSK／帳密，改為「私訊網管索取，或登入實驗室主機 cat 該檔」。「網管」處留有 `<!-- TODO: 網管私訊連結 -->` 待補。
- HackMD 修訂歷史仍保有舊 PSK 與密碼。使用者已知悉，決定不輪換 L2TP 帳密。
