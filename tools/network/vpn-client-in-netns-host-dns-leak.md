---
title: netns 裡的 OpenVPN 2.7 改到主機實體介面的 DNS：ifindex 撞號
scope: tools/network
tags: [openvpn, netns, systemd-resolved, strongswan, xl2tpd, vpn-testing]
status: active
created: 2026-12-09
updated: 2026-12-27
---

在 `ip netns` 裡跑 OpenVPN 2.7 而沒加 `--dns-updown disable` 時，主機 `curl https://...` 會回 000，`curl http://1.1.1.1` 正常。

- 原因：`/usr/libexec/openvpn/dns-updown` 拿 netns 內 tun0 的 ifindex 呼叫 `resolvectl`，主機的 systemd-resolved 把它當成主機上同號的介面。例如 netns 內 tun0 是 ifindex 2，正好等於主機的 `enp0s3`，伺服器推送的 DNS 就被設成 enp0s3 的 `~.` DNS。
- 復原：停掉 openvpn，再對那個主機介面執行 `sudo resolvectl revert enp0s3`。OCI 的 DHCP DNS `169.254.169.254` 會自動回來，不需要 `networkctl reconfigure`。
- 預防：加上 `--dns-updown disable`，DNS 改用 `/etc/netns/<ns>/resolv.conf` 或 `dig @server`。
- 另外兩種客戶端沒有改到主機 DNS：strongSwan 的 charon-systemd（用 swanctl --load-all，config 放 `/etc/netns/<ns>/swanctl/`；`INTERNAL_IP4_DNS` 處理失敗），以及 xl2tpd 用 pppd 加上 `nodefaultroute`。
