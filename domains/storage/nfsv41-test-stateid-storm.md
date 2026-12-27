---
title: NFSv4.1 TEST_STATEID 風暴：load 高、CPU 不忙、程序卡在 D state
scope: domains/storage
status: active
updated: 2026-12-28
tags: [nfs, nfsv4.1, delegation, test_stateid, synology, linux]
---

# NFSv4.1 TEST_STATEID 風暴

NAS（Synology）更新韌體後，Linux 用戶端以 `vers=4.1` 掛載的共用 home 出現此問題。

## 症狀與診斷

- Load 升高、CPU 不忙、大量程序在 D state 等 NFS。隔一段時間讀兩次 `/proc/self/mountstats`，比較該掛載的 `TEST_STATEID` 每秒速率，以及 `GETATTR` 的排隊與往返時間。一般帳號就能讀。
- 每個 NFS 請求會觸發一輪檢查，把手上的 delegation 逐張送 `TEST_STATEID`，其他請求排隊等它做完，所以開很多小檔的程式（coding agent、git）最慢。速率低不代表停止，要看計數是否仍在增加。
- 風暴會拖慢別台：健康主機上的 Claude Code 啟動要 90 秒以上，`--debug-file` 停在 `Renaming ….claude.json.tmp`。
- 找出是哪台：在共用 home 建測試檔，逐台 `cat`，再從另一台用 `rename` 覆蓋。讀過之後會讓 rename 卡 70 秒以上的就是（正常不到 0.1 秒）。
- 由管理者在 tracefs instance 開 `nfs4_sequence_done` 和 `nfs4_cb_recall`，看 `status_flags=0x40`（`SEQ4_STATUS_RECALLABLE_STATE_REVOKED`）的比例，以及 recall 的 `error=-10001`（BADHANDLE）或 BAD_STATEID。

## 原因判斷

SEQUENCE 全帶 0x40，被取樣的 TEST_STATEID 卻都有效，符合伺服器端 delegation 撤銷缺陷：用戶端沒有該 delegation 的紀錄，伺服器仍把它留在 revoked 清單，FREE_STATEID 永遠不會來。這是 [CVE-2026-99369](https://cveawg.mitre.org/api/cve/CVE-2026-99369)，上游修正是 [NFSD `bbfa823f624d`](https://github.com/torvalds/linux/commit/bbfa823f624d)。要請廠商確認韌體哪一版已修。

NAS 日誌的 `NFSD: client … testing state ID with incorrect client ID` 不是這個迴圈的證據，也不能證明 client 的 hostname 重複（Synology 客服曾如此推測）。同一台重新取得 client ID 後也可能出現，迴圈進行時也可能完全沒有。要排除同名，逐台比對 `hostname` 和 `/sys/fs/nfs/net/nfs_client/identifier`（`(null)` 表示沒有另設）。

## 回報給 Synology

- 重開用戶端前先錄 trace，要同時錄到 `0x40` 和 BADHANDLE 的 recall，並保留原始檔。
- 工單的更新通知信沒有回覆內容，也不收回信；要登入 Synology Account 的工單頁讀和回。

## 處理

- 重開用戶端可復原，但會再發。
- 繞法：fstab 的 NFS 掛載改 `vers=4.0`（4.1 才有 TEST_STATEID）。先備份 fstab，重開後用 `findmnt` 確認。驗證過 `TEST_STATEID` 為 0、rename 約 0.1 秒、Claude 啟動恢復到數秒。
- 重開前可先試：同一台把同一個 export 以 `vers=4.0` 暫掛到別處，交錯寫 4 KB 小檔比較。故障主機上 4.0 約快 25 倍，健康主機差距小。兩邊要走同一個 NAS 位址，否則比到的是網路。
- 免重開切換要先排空使用中的掛載：用放在本機檔案系統的 systemd 工作，從 `/` 正常卸載再掛載，然後恢復服務。
- 若新 fstab 會改變 `/home` 的掛法，放在旁邊的檔案，重開前一刻才換上。提早換上時，套件更新觸發的 daemon-reload 可能讓 `home.mount` 蓋住使用中的家目錄。
- 不要全域停用 NAS leases，那會影響所有 client。暫時降低 `delegation_watermark` 沒有解決。

## 用戶端核心更新不一定夠

Ubuntu 的 `7.0.0-43.43` 已含用戶端修正 [`220af23d8639`](https://github.com/torvalds/linux/commit/220af23d8639)。一台重開後歸零，另一台同版仍復發。NAS 更新韌體也不一定修好。新連線的短測無法預測長時間後是否復發。

[RFC 8881 §18.46.3](https://www.rfc-editor.org/rfc/rfc8881.html#section-18.46.3) · HAPI Codex 因此逾時見 [Codex 與 NFS 冷啟動](../../tools/hapi/codex-nfs-cold-start.md)

私人細節：用 `qmd.sh --private` 搜尋「TEST_STATEID」。
