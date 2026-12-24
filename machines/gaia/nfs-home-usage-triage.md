---
title: 實驗室 /home 空間驟減：先讀每日統計檔，再找爆量的模擬 log
scope: machines/gaia
machine: gaia
status: active
created: 2026-12-25
updated: 2026-12-25
tags: [nas, nfs, disk-usage, vcs, log, snapshot]
---

# 找出誰用掉空間

- 不要對 `/home` 遞迴 `du`。NAS 每天用排程把每人用量寫到 `nfs-home` 根目錄的 `.disk-usage.tsv`（`<bytes>\t<path>`），任何帳號都能讀，`sort -rn` 就有排名。先看檔案 mtime 確認是當天的。
- `/home` 和 `/apps` 是同一個 volume，`df` 數字相同，不要相加。統計檔是十進位 bytes，`df -h` 是 TiB，比較前先換算。
- 對最大的那個家目錄逐項 `du`，每項各加 `timeout`；逾時的就是目標。再用 `find <dir> -type f -size +1G -printf '%s\t%b\t%TY-%Tm-%Td\t%p\n'` 找檔案。目錄項目多時會超過 5 分鐘，直接放背景跑。

# 常見原因：gate-level／post-layout 模擬的 log

- 症狀：多個 `r.log` 各達 TB 級，內容是重複的 `Timing violation in ...`（`$width`、`$setuphold`）。log 開頭若有 `Warning-[STASKW_RMCOF] Cannot open file`，代表 `$readmem` 沒讀到測資，結果不能用。sweep 子目錄多一層時，`../` 相對路徑會失效。
- testbench 有 cycle 上限也擋不住，因為每個 cycle 可印出數千條 violation。跑 sweep 前確認測資路徑，並用 `+no_tchk_msg` 或 `| head -c 1G` 限制 log。
- TB 級的 log 只用 `head -c`、`tail -c` 抽樣，不要 `grep` 或 `cat` 整個檔案。

# 刪除前後

- 檔案是別人的就通知擁有者自己刪，不要代刪。確認各主機沒有程序還開著檔案。
- 用 Linux 經 NFS `rm`。`nfs-home` 的資源回收筒是開的，從 File Station 或 SMB 刪除可能只是移進回收筒。刪完看 `df -h /home` 和 `nfs-home` 根目錄的 `#recycle`；btrfs 背景回收，數字會晚一點更新。
- 快照會讓刪除不釋放空間。2026-12-25 查過：兩個 share 都沒有快照和排程，也沒裝 Snapshot Replication、Hyper Backup，所以誤刪無法從 NAS 救回。之後若有人啟用快照，要重查。
- 查快照要登入 DSM，方法見 [[machines/gaia/dsm-api-apps-share]]。帳密在 Mac 的 `vault`，zeus 上沒有；Mac 連不到 NAS 區網時，經 zeus 開臨時 SSH 轉發，用完關掉。判斷「0 個快照」是真的：查不存在的 share 應回錯誤 `402`；兩個 share 的實體用量合計也應接近 volume 已用量。
