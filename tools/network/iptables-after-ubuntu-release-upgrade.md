---
title: "Ubuntu 大版本升級後 iptables 規則重複：用規格刪會刪到放行 SSH 的那條"
scope: tools/network
status: active
updated: 2026-12-28
tags: [ubuntu, iptables, netfilter-persistent, do-release-upgrade, docker, tailscale]
---

`do-release-upgrade` 會重存 `/etc/iptables/rules.v4` 和 `rules.v6`，把 Docker、Tailscale 執行時加的 chain 也存進去，INPUT 還可能多一整組重複規則。升級後從這兩個檔案清掉它們。

**不要用規格刪重複規則。** `iptables -D INPUT <規格>` 刪掉的是第一個符合的那條。重複規則存在時，可能刪到 REJECT 前面放行 SSH 的那條，SSH 立刻被拒絕。先 `iptables -L INPUT --line-numbers -n`，用編號刪，而且只刪第一個 REJECT 之後的規則（那些本來就匹配不到）。

私人細節：用 qmd.sh --private 搜尋「Ubuntu 26.04 升級 救援路徑」
