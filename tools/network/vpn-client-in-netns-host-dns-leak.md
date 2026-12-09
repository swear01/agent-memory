---
title: 在 network namespace 裡跑 VPN 客戶端，DNS hook 仍會改到主機的 systemd-resolved
scope: tools/network
tags: [openvpn, netns, systemd-resolved, strongswan, xl2tpd, vpn-testing, swever]
status: active
created: 2026-12-09
updated: 2026-12-09
---

用 `ip netns` 做 VPN 隔離時，路由和 IP 確實隔離了，但 D-Bus 沒有。OpenVPN 2.7 預設的 `/usr/libexec/openvpn/dns-updown` 拿 netns 內 tun0 的 ifindex 去呼叫 `resolvectl`，主機的 systemd-resolved 會把這個 ifindex 當成主機上的同號介面。2026-12-09 在 swever 上，netns 的 tun0 是 ifindex 2，正好等於主機 `enp0s3`。伺服器推送的 `dhcp-option DNS 192.168.1.1` 因此被設成主機 enp0s3 的 `~.` DNS，主機 DNS 解析中斷約 2.5 分鐘，但預設路由完全沒變。

- 先發現的症狀是主機 `curl https://...` 回 000，而 `curl http://1.1.1.1` 正常；這時要看 `resolvectl status`，不是看路由。
- 復原：停掉 openvpn，再 `sudo resolvectl revert enp0s3`。OCI 的 DHCP DNS `169.254.169.254` 會自動回來，不需要 `networkctl reconfigure`。
- 預防：netns 裡的 OpenVPN 要加 `--dns-updown disable`；DNS 改用 `/etc/netns/<ns>/resolv.conf`（`ip netns exec` 會 bind mount 它）或 `dig @server`。加旗標後重連兩次，主機 DNS 都沒被改到。
- 其他：在 netns 裡跑 charon-systemd（strongSwan）時，PSK 用 swanctl `--load-all`，config 放 `/etc/netns/<ns>/swanctl/`；charon 收到 `INTERNAL_IP4_DNS` 處理失敗，沒有改到主機。xl2tpd 用 pppd 時加上 `nodefaultroute`，也沒有碰主機 DNS。

swever 上的 DVLab VPN 外部量測流程與結果見 [[ikev2-vpn-dual-mode-and-windows-client]]。
