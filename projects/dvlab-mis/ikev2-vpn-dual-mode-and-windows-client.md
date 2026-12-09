---
title: DVLab IKEv2 VPN 現況與 Windows 用戶端排查
scope: projects/dvlab-mis
project: dvlab-mis
status: active
updated: 2026-10-06
tags: [vpn, ikev2, windows, powershell, certificate, eap, psk, archive, dvlab-mis]
---

## 安裝包與認證

- **Windows 安裝腳本完成卻連不上。** 2026-10-06 的方案是 Windows 原生 IKEv2 `MachineCertificate`，Apple／Android 保持原 PSK，兩者共用原 VPN 入口。舊 Windows PSK 與退役 EAP 文件只用於查歷史。共用 `<vpn-root>` 的根目錄每協定只有一份目前 ZIP 及 SHA-256，歷史在 `archive/`。依 `sha256sum -c`、內容 validator 及 PowerShell parser 驗證發布。正式 Restricted Google Docs、公開 HackMD 各自讀回，公開指南不寫密鑰。
- **同 IP 的憑證協商卻落到 PSK 規則。** 在非 H 系列 Zyxel USG FLEX 200 V5.42，Phase 1 和 Phase 2 都要和既有 PSK proposal 區別；只改 DH 曾選錯規則。當時 PSK 為 AES256/SHA256，Windows 為 AES128/SHA256、DH14、no PFS、獨立 pool。若已連線只有內網，核對新連線也在 `IPSec_VPN` 與 `VPN_To_WAN_SNAT`。入口和雙 WAN 出口是不同驗收點，`write` 成功與 startup config 讀回分開。
- **Linux 或 parser 通過，就開放所有人使用。** enrollment ZIP 內含共用簽發密鑰，只發既有成員。Windows `certreq` 在 LocalMachine 生成不可匯出的私鑰，經 HTTPS 領個別憑證。公開 client CA 與 Zyxel server cert 分開釘選。外部 Linux 已驗證雙認證同時連線、重連、內網、直接 DNS 查詢、外網；系統 DNS 自動設定與 Windows 實機首裝、key attachment 和無帳密重連仍須分開驗證。

## 辨識舊故障

- **`Set-RasphonePreSharedKey`／`PropertyNotFoundStrict`。** 從公告的目前憑證版重取安裝包。舊版錯把 rasphone.pbk 固定當 Unicode，又對 scalar 或 null 讀 `.Count`。維護類似腳本時辨識 BOM／編碼，使用 `@(Get-Content ...)` 保持陣列；`SplitTunneling = $false` 也能宣告全流量，不靠是否出現 `0.0.0.0/0` 字串判斷。
- **RasClient 20226／828，五分鐘附近斷線。** 啟用管理員後用 `Get-NetIPsecQuickModeSA` 讀新連線的實際 `IdleDurationSeconds`，分開看 profile、ActiveStore、PersistentStore 和事件時間。舊 EAP 實測把全局與 RRAS 值設為 3600，重連及重啟 RasMan／IKEEXT 後 SA 仍 300；Windows 11 Home 的 `netsh ras set ikev2connection idletimeout=60` 亦回參數錯誤。仍無重新開機與長閒置對照，不能把這些操作當成功修法。

[原始紀錄](https://github.com/swear01/agent-memory/blob/54da0f0adfdb3dacb3bca59a729b12975d44ec9b/projects/dvlab-mis/ikev2-vpn-dual-mode-and-windows-client.md)

## 防火牆唯讀登入與 VPN 出口（2026-12-08）

- 登入帳號 `admin`，密碼在私有網管文件 `353 network setup manual(private)` 的 `[firewall]` 區塊。vault 的 `http://192.168.1.1` 不是防火牆帳密（帳號欄是瀏覽器誤存的「繁體中文」），不要用它。從 Mac 用 `ssh -tt -o ProxyJump=zeus admin@192.168.1.1` 加 expect 可行，密碼只放 env。
- 可用的唯讀指令還有 `show interface-group SYSTEM_DEFAULT_WAN_TRUNK`、`show policy-route`、`show ip route`、`show interface all`、`show system default-snat`；`show trunk` 會 parse error。
- `.145` 同時是 `wan2` 本身的介面 IP 和 mazu 1:1 NAT 的位址。所以「出口是 .145」只代表走了 wan2，不代表套到 mazu 的 NAT。
- 預設 trunk 是 LLF（wan1 加 wan2），而且只有一條 policy route：L2TP 位址池 → trunk。IKEv2 位址池（50.x、53.x）沒有 policy route，所以 VPN 出口會在 .141 和 .145 之間浮動。
- 2026-12-08 已套用並 `write`：`object-group address DVLab_VPN_POOLS_50_51`（包含 50.x 和 51.x 兩個位址池），加上最前面的 `policy 1`（description `VPN50_51_wan1_141`，`next-hop interface wan1`，`snat outgoing-interface`）。原本的 L2TP→trunk 規則變成 `policy 2`。同日稍後把 53.x（`DVLab_Windows_141_POOL`，Windows 憑證位址池）也加進群組，所以三組 VPN 位址池（50/51/53）都固定走 wan1/.141。53.x 的回滾：進入 group 後下 `no address-object DVLab_Windows_141_POOL`，再 `write`。回滾：`no policy 1`（先核對 description）、`no object-group address DVLab_VPN_POOLS_50_51`、`write`。
- V5.42 CLI 細節：`policy insert 1` 建立的規則預設就是 active，子模式內打 `activate` 會 parse error。expect 比對提示字元要用 `[\r\n]Router(\(...\))?[>#]`，並開 `log_user 1` 串流輸出，否則 running-config 會被截斷或逾時。
- 2026-12-09 已在 Zyxel 加上靜態路由並 `write`：`ip route 10.208.53.0 255.255.255.0 192.168.1.10`（走 lan1）。這是 ASUS OpenVPN 客戶端回程的永久機制，讓 ASUS 不必做 SNAT。回滾：`no ip route 10.208.53.0 255.255.255.0 192.168.1.10`，再 `write`。只給閘道 IP 時，設備會自動判定介面是 lan1（已用 `show ip route` 確認）。
- 2026-12-09 同日移除了這條 `ip route 10.208.53.0/24 → 192.168.1.10`，已 `write`。實測沒有效果：內網主機回給 10.208.53.x 的封包會被 Zyxel 丟掉（推測是同介面進出、非對稱路由造成），從用戶端把公網位址導進隧道也收不到回應。ASUS OpenVPN 回到 SNAT 做法；不要再用 Zyxel 靜態路由取代 ASUS 的 SNAT。
- 2026-12-09 在 zeus 架設 OpenVPN：`openvpn-server@dvlab`，tcp/1194，位址池 10.208.54.0/24，只用憑證驗證、全通道。用戶端流量在 zeus 上 SNAT 成 192.168.1.240（由 `dvlab-egress-alias.service` 加上這個位址，`dvlab-openvpn-nat.service` 負責 NAT 和放行），Zyxel 再用 policy 1 把它送往 .141。Zyxel lan1 開了 `ip ip-mac-binding`，所以 zeus 的 MAC 只能用 .201 出去，次要位址會被 `ipmac-binding DROP PACKET` 丟掉，必須加 `ip ip-mac-binding exempt DVLab_SHARED_EGRESS 192.168.1.240 192.168.1.249`。設定裡還有 `arp reply restricted`，所以 zeus 設了 `arp_announce=2`（`/etc/sysctl.d/60-dvlab-arp-announce.conf`）。`DVLab_SHARED_EGRESS_141`（.240–.249）已加進 `DVLab_VPN_POOLS_50_51`，並已 `write`。
- 2026-12-09 正式切換：Zyxel 的 `ip virtual-server DVLab_ASUS_OpenVPN`（名稱保留）改成 .141:443 → 192.168.1.201:1194；`secure-policy 21` 的 `destinationip` 改成 `zeus_internal`，已 `write`。mazu 發布目錄 `dvlab-vpn` 裡的 `DVLAB.ovpn`換成 zeus 版（只用憑證），ASUS 版移到 `archive/DVLAB-asus-20261209.ovpn`。ASUS 的 OpenVPN 已不再對外。
