---
title: NFS 來源的 tar／7z 備份變慢：網卡掉到 100 Mb/s 與容易誤讀的指標
scope: tools/archives
status: active
updated: 2026-12-28
tags: [backup, nfs, ethtool, nfsiostat, read_ahead, throughput]
---

## 網路

- 先用 `ethtool <網卡>` 看現在協商的速率。曾有一次整個備份慢，只因網卡掉到 100 Mb/s，重新協商後回到 1 Gb/s。再查 carrier 變動次數與核心的 `NFS server not responding`。
- NetworkManager 的 `auto-negotiate=no` 搭配空的 speed／duplex，不代表網卡真的關了自動協商。
- 換用同一台 NAS 的另一個 IP 沒有幫助，如果兩個 IP 都走同一張慢網卡。

## 誤讀的指標與參數

- 整段平均、全機 swap、單次 iowait 都不能說明這個程序的瓶頸。一般帳號跑 `pidstat` 得到 `-1` 是沒有權限，不是零。
- 自寫的 NFS RPC 探測程式沒用保留來源埠時會得到 `NFS4ERR_PERM`，不能據此說伺服器不支援。
- 大量循序讀取時可以暫時調高該掛載 BDI 的 `read_ahead_kb`（例如 128 改 1024），結束後改回。它影響同一掛載的所有人，也不保證加速小檔或隨機讀取。

私人細節：用 `qmd.sh --private` 搜尋「長備份 網卡協商」
