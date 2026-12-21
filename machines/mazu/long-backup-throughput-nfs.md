---
title: Mazu 長備份變慢：NIC 協商、NFS 與程序瓶頸判讀
scope: machines/mazu
machine: mazu
status: active
created: 2026-09-04
updated: 2026-12-22
tags: [backup, nfs, ethtool, nfsiostat, read_ahead, throughput]
---

# Mazu 備份變慢時先找出哪一段是瓶頸

先用 `ethtool` 查當下本機 NIC 與直連設備的協商速率。再查 route、kernel carrier changes 和 NFS server not responding，確認慢的是哪一段。

## 網路協商

- 100 Mbps 曾限制 Mazu。授權後 renegotiate 恢復到 1 Gbps，但未確認實體根因。
- NetworkManager `auto-negotiate=no` 配空 speed/duplex，不等同 live autoneg disabled。
- 兩個 NAS IP 若同走本機慢介面，換 IP 無法避開。

## 判讀 NFS 與程序瓶頸

- NFS per-mount `nfsiostat` 第一筆是累積值。取短區間的差分，並加上 tar bytes、process wait channel、7zz CPU 與磁碟速率一起看。
- 慢的小檔案可同時出現大檔 direct I/O 正常、7zz 幾乎 idle、無重傳的情況。
- tar 或 tee 阻塞寫 pipe，而 7zz 持續吃 CPU，表示當下瓶頸在壓縮。
- 整段平均、全機 swap、單次 iowait 都不等於此程序的瓶頸。
- 權限不足的 pidstat `-1` 要以有權限的 proc counters 重查。

## NFS 參數

- NFS server 的 `maxread/maxwrite` 可低於 client 指定值。
- RPC 應用要保留來源埠，否則 `NFS4ERR_PERM` 不能證明伺服器不支援該屬性。
- 先確認實際 mount 與共用的 BDI。
- 只有大量循序讀取時才考慮暫調 `read_ahead_kb`（Mazu 當時從 128 調到 1024 KiB），結束後恢復原值。這會影響共用 mount，也不保證加速小檔或隨機讀取。
- NAS 的 DSM API 可另看負載；首份速率可能為零。
