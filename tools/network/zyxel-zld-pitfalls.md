---
title: "Zyxel ZLDCLI 與 VPN 陷阱"
scope: tools/network
status: active
updated: 2026-12-28
---

# Zyxel ZLDCLI 與 VPN 陷阱

- **改了 DHCP pool 的 `host` 仍發舊位址**（`show ip dhcp binding` 已顯示新值）。到該 `interface` 下 `no ip dhcp-pool <name>` 再 `ip dhcp-pool <name>`。改主機 IP 時一併查 NFS export 名單並實際掛載。防火牆規則引用的 address-object、服務的 `--bind` 與監控清單也要跟著改。
- **用戶端經 SSH 換新租約會斷線。** 用 `systemd-run` 執行 `nmcli con down`、刪除 NetworkManager 的該介面 lease、`nmcli con up`，斷線後仍會跑完。
- **IKEv2 憑證協商落到 PSK 規則。** Phase 1 與 Phase 2 的 proposal 都要和既有 PSK 規則區別；只改 DH group 可能仍選錯。
- **VPN 出口 IP 在兩條 WAN 之間浮動。** VPN 位址池沒有自己的 policy route 時會走預設 trunk。為位址池加一條 `next-hop interface <wan>`、`snat outgoing-interface` 的規則。
- **主機加的第二個 IP 出不去，log 為 `ipmac-binding DROP PACKET`。** 介面開了 `ip ip-mac-binding`，MAC 只能用綁定的 IP；為該位址加 `ip ip-mac-binding exempt`。
- **以靜態路由讓 VPN 回程經同一 LAN 的另一台閘道，沒有效果。** 推測是同介面進出、路由不對稱而被丟棄；改在 VPN 主機上做 SNAT。
- `policy insert 1` 的規則預設 active，子模式內打 `activate` 會 parse error。expect 比對提示字元用 `[\r\n]Router(\(...\))?[>#]` 並開 `log_user 1`，否則長輸出會截斷。
- 唯讀查詢可用 `show policy-route`、`show ip route`、`show interface all`、`show system default-snat`；`show trunk` 會 parse error。
- 沒有 `show startup-config`；用 `dir /conf` 看 `startup-config.conf` 時間戳，逐行比對走 Web 匯出。
- DNS：用 `show ip dns server database` 看轉送規則，用 `ip dns server zone-forwarder <index> * user-defined <DNS> interface <wan>` 修改。

私人細節：用 `qmd.sh --private` 搜尋「Zyxel」。
