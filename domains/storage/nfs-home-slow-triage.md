---
title: 共用 NFS 家目錄變慢：先分出是哪一種慢
scope: domains/storage
status: active
updated: 2026-12-28
tags: [nfs, mountstats, latency, memory.high, page-cache, small-files, du, cron]
---

# 共用 NFS 家目錄變慢：先分出是哪一種慢

CPU 閒、記憶體夠，但很多程序在 `D` state 時照這份查。`df`、`stat`、`ls` 仍可能很快，要量寫入才看得出來：在各台的 `~` 計時 `touch` 加 `rm`（正常約 0.01 秒），或用同一支腳本寫 4 KB 小檔，單程序和 64 程序各測一次。

- 先按「掛哪一台 NAS」把主機分組。兩台 NAS、同一台 NAS 的幾台主機，都可能各慢各的。
- 只要有一台健康主機多程序能到每秒近萬檔，NAS 就沒有「每秒檔案數上限」這種固定限制，問題在個別主機。

| 看到什麼 | 原因 | 怎麼確認 |
|---|---|---|
| 單程序每秒只有數檔，網路延遲正常 | NFSv4.1 狀態檢查風暴 | `/proc/self/mountstats` 的 `TEST_STATEID` 一直增加，見 [TEST_STATEID 風暴](nfsv41-test-stateid-storm.md) |
| 多台同時慢，`nfsiostat` 的 `avg exe` 到秒級 | 有人在掃 NFS：`find / …`、多個平行 `du`、大量模擬輸出 | 各台列出 `D` state 程序與執行時間 |
| 網卡讀取貼著線速（1 GbE 約 118–122 MB/s） | 某人的工作頂到 cgroup `memory.high`，核心不斷丟掉檔案快取再重讀 | 該 slice 的 refault 量和 NFS READ 量相近；見 [user slice 記憶體上限](../../tools/systemd/user-slice-memory-limits.md) |
| 自己沒流量，延遲卻比別台高 | 和塞滿網路的主機共用 NAS 的同一個網口（推論） | 比較走不同 NAS IP 的主機延遲 |
| 第一次執行很慢，馬上再跑就快 | 大型執行檔放在 NFS，已被擠出本機快取 | 冷、熱各跑一次。377 MB 的 CLI：冷 18 秒，熱 2.9 秒 |
| 所有主機的單程序都是每秒一兩百到數百檔 | 正常，每檔要來回數趟。延遲 1 ms 時約 300 檔 | 多程序並行會上升 |

## 處理

- **排程 `du` 會自己疊起來。** 每 2 小時逐一 `du` 每個家目錄的 root cron，資料變大後一輪跑不完又沒有鎖，累積成 11 個同時掃描。只殺 `du` 沒用，要從 process tree 找到 cron 改掉排程；保留的話加 `flock -n`，或改在 NAS 上統計。
- 頂到 `memory.high` 的工作不會 OOM，只會一直卡著。減少它的 worker 數，加大頻寬沒有用。
- 量測陷阱：`ssh host 'bash -s'` 跑的探測中斷後，遠端程序可能還留著並混進後面的量測。收尾時以 PID 確認都結束。

私人細節：用 `qmd.sh --private` 搜尋「nfs home slow triage」。
