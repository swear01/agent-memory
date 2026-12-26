---
title: Gaia DSM 升級與升級後的 NFS 復原
scope: machines/gaia
machine: gaia
status: active
updated: 2026-12-27
tags: [synology, dsm, upgrade, nfs, 升級]
---

Gaia（DS1821+）目前是 DSM 7.4.1-90080 Update 2。升級路徑依機型與當時的 build 重查[官方升級路徑](https://www.synology.com/api/support/findUpgradeSteps?from_ver=69057&to_ver=90080&product=DS1821%2B)。完整 PAT 安裝後的 Update 編號可能高於下載檔標示，所以每次重新登入 Info Center 核對版本，已達指定版本即可結束安裝。

DSM 管理頁可登入時，Linux 客戶端可能仍在恢復 NFS。每個階段先從 Storage Manager 核對集區、Volume 和各硬碟，再從每台客戶端實讀兩個 export，並比較重開機前後的 NFS I/O 與鎖回收錯誤。NFSv4.1 風暴的辨識與驗證見 [[machines/cthulhu/nfs-test-stateid-storm]]。
