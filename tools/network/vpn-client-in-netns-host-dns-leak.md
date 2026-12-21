---
title: 在 network namespace 裡跑 VPN 客戶端，DNS hook 仍會改到主機的 systemd-resolved
scope: tools/network
tags: [openvpn, netns, systemd-resolved, strongswan, xl2tpd, vpn-testing, swever]
status: active
created: 2026-12-09
updated: 2026-12-22
---

用 `ip netns` 做 VPN 隔離時，路由和 IP 會隔離，D-Bus 不會。

症狀：主機 `curl https://...` 回 000，但 `curl http://1.1.1.1` 正常。此時看 `resolvectl status`，不要先查路由；預設路由沒有改變。

原因：OpenVPN 2.7 預設的 `/usr/libexec/openvpn/dns-updown` 會拿 netns 內 tun0 的 ifindex 呼叫 `resolvectl`，主機的 systemd-resolved 會把它當成主機上同號的介面。例如 netns 內 tun0 是 ifindex 2，正好等於主機的 `enp0s3`，於是伺服器推送的 `dhcp-option DNS 192.168.1.1` 被設成 enp0s3 的 `~.` DNS。

- 復原：停掉 openvpn，再執行 `sudo resolvectl revert enp0s3`。OCI 的 DHCP DNS `169.254.169.254` 會自動回來，不需要 `networkctl reconfigure`。
- 預防：netns 裡的 OpenVPN 加上 `--dns-updown disable`；DNS 改用 `/etc/netns/<ns>/resolv.conf`（`ip netns exec` 會 bind mount 它）或 `dig @server`。
- 另外兩種客戶端：strongSwan 的 charon-systemd 在 netns 內時，PSK 用 swanctl --load-all，config 放 `/etc/netns/<ns>/swanctl/`；收到 `INTERNAL_IP4_DNS` 處理失敗，但沒有改到主機。xl2tpd 用 pppd 時加上 `nodefaultroute`，也沒有碰主機 DNS。

swever 上的 DVLab VPN 外部量測流程見 [[ikev2-vpn-dual-mode-and-windows-client]]。
