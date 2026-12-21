---
title: oracle 升級到 Ubuntu 26.04 後的內核重啟、iptables 與救援路徑
scope: machines/oracle
tags: [oracle, ubuntu, iptables, netfilter-persistent, tailscale, hapi, security]
status: active
created: 2026-11-21
updated: 2026-12-22
---

oracle（hostname `swever`）已升到 Ubuntu 26.04.1 LTS，內核 `7.0.0-1016-oracle`。sudo-rs 對 oracle-cloud-agent sudoers 的警告見 [[ubuntu-2604-sudo-rs]]。

## 新內核需要重啟才生效

Ubuntu 已不再維護 linux-oracle-6.17 這條線（tracker 標成 "Ignored end of life"），所以它收不到 CVE-2026-98432（TCP RCE，CVSS 9.8）的修補。unattended-upgrades 沒開 `Automatic-Reboot`，新內核不會自動生效，要定期看 `/var/run/reboot-required`。

## release upgrade 會重存 iptables 規則

- `do-release-upgrade` 過程中，`/etc/iptables/rules.v4` 和 `rules.v6` 被重新存檔。Docker 和 Tailscale 執行時加的 chain 也被存進去，INPUT 還多了一整組重複規則。
- 乾淨的 rules.v4：INPUT 只放行 22，最後 REJECT。43005 和 53346 已移除。

## 不要用規格刪重複的 iptables 規則

INPUT 有重複規則時，`iptables -D INPUT <規格>` 刪掉的是第一個符合的那條。結果刪到的是 REJECT 前面那條 22，公網 SSH 馬上被拒絕。要刪就用規則編號，而且只刪第一個 REJECT 之後的規則（那些本來就不會被匹配到）。

## SSH 斷掉時的救援路徑

1. hapi：oracle 的 runner 是主動連 hub 的，不需要 22 port。用 `hapi spawn-peer --machine <oracle-machine-id> --dir <remote-home> ...` 開 session，讓它在機器上執行修復指令。
2. Tailscale：oracle 一直在 tailnet 上（`100.126.43.9`），ts-input 排在 REJECT 前面。但前提是 Mac 的 Tailscale 也要開著。Mac 端的 Tailscale 已設成開機自啟動，見 [[tailscale-autostart]]。從 M5 連線用 `ssh ubuntu@100.126.43.9`。
3. OCI：用 `oci compute instance action --action reset` 或 serial console，見 hapi skill 的 fleet-ops。
