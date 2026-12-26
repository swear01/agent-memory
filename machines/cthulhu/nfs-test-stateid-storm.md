---
title: 實驗室主機的 NFSv4.1 TEST_STATEID 風暴
scope: machines/cthulhu
machine: [cthulhu, mazu, athena]
status: recurs on DSM 7.4.1 Update 2, all six lab hosts set to NFSv4.0 from their next boot
updated: 2026-12-27
tags: [nfs, nfsv4.1, delegation, test_stateid, kernel-module, synology]
---

Gaia 升到 DSM 7.4.1-90080 Update 2 後，mazu 的正式 `/home` 和 `/apps` 掛為 NFSv4.1（fstab 兩筆均明訂 `vers=4.1`）。HAPI Codex socket worker 仍有獨立的 4.0 home 視圖。HAPI 首則回覆能驗證服務，但觀察主機的 4.1 必須在主機正式掛載上執行。

## 掛載與卸載

- 有使用中的掛載須先排空。`/apps` 可直接正常卸載。`/home` 要先在獲准的維護時段短停 Hub、Runner、tunnel、DGX VPN、DeepSeek gateway 與相關使用者服務。
- 使用本機檔案系統上的 systemd 工作，從 `/` 執行正常卸載及重新掛載，再復原服務。
- 免重開切換時也要確認 CI 與 Snap 的隔離環境，見 [[machines/mazu/apps-nfs-mount]]。
- 新連線的短測無法預測長時間運行後是否復發。

## 症狀與診斷

- 若 load 升高、CPU 不忙、大量程序在 D state 等 NFS，或 mazu 的 HAPI Codex 出現 `startup is still unconfirmed`，用兩次 `/proc/self/mountstats` 比較 `/home` 的 `TEST_STATEID` 每秒速率，以及 `GETATTR` 排隊與往返時間。一般帳號可讀自己的 mountstats。
- 排隊明顯偏高時，由有權限的管理者讀 `nfs4:nfs4_sequence_done`，按 `status_flags` 和 `error` 計數。

## 復發特徵與判斷

- mazu 復發時成功的 SEQUENCE 全帶 `0x40 SEQ4_STATUS_RECALLABLE_STATE_REVOKED`，但被取樣的 TEST_STATEID 都仍有效。
- athena 在 DSM 7.4.1 Update 2 上復發，追蹤到 `nfs4_cb_recall error=-10001 (BADHANDLE)`，符合 NAS 端缺陷 CVE-2026-99369（上游修正 `bbfa823f624d`）：用戶端沒有該 delegation 紀錄，NAS 仍留在 revoked 清單，FREE_STATEID 永遠不會來。
- 重現證據：在 tracefs instance 開 `nfs4_sequence_done` 和 `nfs4_cb_recall`，看 `status_flags=0x40` 比例與 recall 的 BADHANDLE／BAD_STATEID。
- 復原靠重開用戶端，會再發。六台（含 utux）fstab 的 `/home`、`/apps` 都已改 `vers=4.0`（4.1 才有 TEST_STATEID），utux 以外五台的備份為 `/etc/fstab.bak-nfs41-20261224`。各機重開後才生效，用 `findmnt` 確認，再觀察是否穩定。
- 把單一使用者掛載換成整個 `/home` 時，新 fstab 放在旁邊的檔案，重開前一刻才換上。提早換上後，任何套件更新觸發的 daemon-reload 都可能讓 `home.mount` 蓋住使用中的本機家目錄。
- 重開前要確認 4.0 是否有效，可在同一台把 `nfs-home` 以 `vers=4.0` 暫掛到本機目錄，交錯寫 4 KB 小檔比較。athena 上 4.0 約快 25 倍，健康主機差距小。兩邊要走同一個 NAS 位址，否則比到的是網路埠壅塞。
- 避免全域停用 NAS leases，這會影響所有 client。[RFC 8881 §18.46.3](https://www.rfc-editor.org/rfc/rfc8881.html#section-18.46.3) · [NFSD 修正](https://github.com/torvalds/linux/commit/bbfa823f624d)
- DSM 7.4.1 Update 2 沒有修好風暴。更新與用戶端復原流程見 [[machines/gaia/dsm-upgrade-nfs-recovery]]。

## NAS 韌體

- 故障時 Gaia 經 DSM 確認是 DS1821+、`7.2.1-69057 Update 13`。
- Synology 公開的 V1000 GPL 核心基線（7.2-64570、7.2-72806、7.3-86009、7.4-90080）均為 Linux 4.4.302。所查 NFSD 原始碼仍保留 revoked delegation 清單與舊 recall 處理，未見上游 `bbfa823f624d` 對已拒絕 recall 的處理。
- 基線原始碼不能證明特定 Update 的執行中模組內容。原廠也未公開確認能修此症狀的 DSM build。
- 已向 Synology 開支援單 #4089263，2026-12-25 送出，當時狀態 Processing。
- 要正式恢復 NFSv4.1，請 Synology 對照該修正、callback 回覆與 server state，確認支援的修正版。[Synology GPL 原始碼](https://archive.synology.com/download/ToolChain/Synology%20NAS%20GPL%20Source) · [DS1821+ 發行說明](https://www.synology.com/en-us/releaseNote/DSM?model=DS1821%2B)

## Ubuntu kernel 修正

- Ubuntu 官方簽章 kernel `7.0.0-43.43` 已含用戶端修正 `220af23d8639`，取代已撤除的 -38 自編模組，不要再用 -38 自編模組。[用戶端修正](https://github.com/torvalds/linux/commit/220af23d8639)
- cthulhu 重開後 TEST_STATEID 歸零且 delegation 仍生效。
- mazu 同版仍復發。`-44.44` 的六個相關用戶端檔案與 `-43.43` 相同。
- 換 kernel 前核對實際 apt 版本與 `modinfo -k <kver> -n nvidia`，參考 [[machines/hapi-fleet/ubuntu-gpu-maintenance-plan]] 和 [[machines/hapi-fleet/storage-migration-2026]]。

## HAPI 等待時限

- mazu 短暫降低 `delegation_watermark` 後，`thread/start` 仍超過 HAPI v0.36.7.1 的 20 秒等待時間，設定已還原。[HAPI RPC 時限](https://github.com/swear01/hapi/blob/v0.36.7.1/cli/src/codex/codexAppServerClient.ts#L348-L350)
- 驗證須從正式 Runner 開新 session 並收到模型回覆，同時複查 RPC 速率及排隊時間。參考 [[codex-mazu-nfs-launcher]]。
