---
title: 重開機卡住數小時：NFS 掛載 busy，網路卻先停了
scope: tools/systemd
status: active
updated: 2026-12-28
tags: [systemd, nfs, shutdown, reboot, umount]
---

# 重開機卡住數小時：NFS 掛載 busy，網路卻先停了

- **症狀：** 遠端下正常重開命令後主機失聯，同網段 ARP 也沒回應。現場重開後看上一輪 journal，舊核心一直活著，不斷記錄連不到 NFS server（約 9.5 小時）。
- **日誌順序：** 卸載 NFS 掛載點報 `device is busy` → 網路服務停止 → NFS 用戶端（`hard`）持續重試。日誌沒有留下是哪個程序占住掛載。
- **容易看錯：** systemd 的順序只等卸載動作結束，**卸載失敗也會繼續往下走**。檢查 `After=`／`_netdev` 沒問題，不代表不會卡。以前重開成功過也不能證明安全。

用家目錄在本機磁碟的帳號登入，工作目錄不要在 NFS 上。重開前先停掉使用 NFS 的工作和 automount（否則卸載後又被掛回），趁網路還通逐一正常卸載。任何一個 busy 或逾時就中止重開，恢復剛才停掉的掛載與服務；全部卸載後才重開。

包成腳本時，另外處理巢狀掛載、排隊中的 mount job，以及 systemd 拒絕重開時的還原。直接打 `reboot` 仍會繞過腳本。

驗證狀態：根因由關機日誌順序推得；腳本只通過模擬測試。

私人細節：用 `qmd.sh --private` 搜尋「shutdown hang busy nfs unmount」。
