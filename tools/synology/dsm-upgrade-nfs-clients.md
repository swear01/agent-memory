---
title: Synology DSM 升級路徑與升級後的 NFS 用戶端檢查
scope: tools/synology
status: active
updated: 2026-12-28
tags: [synology, dsm, upgrade, nfs, 升級]
---

# DSM 升級與升級後的 NFS 用戶端檢查

- 升級路徑依機型與目前 build 查官方 API，不要沿用舊紀錄：`https://www.synology.com/api/support/findUpgradeSteps?from_ver=<目前 build>&to_ver=<目標 build>&product=<機型，+ 寫成 %2B>`。
- 完整 PAT 安裝後的 Update 編號可能高於下載檔標示。每次重新登入 Info Center 核對版本，已達目標就不必再裝。
- DSM 能登入不代表 NFS 已恢復。每個階段後從每台用戶端實際讀每個 export，並比較重開機前後的 NFS I/O 與鎖回收錯誤。
- 安裝期間硬碟可能短暫回報 `system_crashed`（系統分割區異常），而集區、Volume 和 SMART 都正常。遇過一次，重開後消失，原因未確認。確認全部硬碟正常再進下一階段。
- 用戶端是 hard mount 時，NAS 重開期間 I/O 會暫停等待。一次三階段升級沒有先停掉用戶端的長工作，五台的掛載每次都恢復；應用程式自己的逾時仍是風險。
- 查 NFSv4 delegation 或 state 問題時，DSM 的 Log Center 沒有相關紀錄，要從用戶端取證。
- 升級後用戶端 load 高、程序卡在 D state，見 [NFSv4.1 TEST_STATEID 風暴](../../domains/storage/nfsv41-test-stateid-storm.md)。

私人細節：用 `qmd.sh --private` 搜尋「DSM」。
