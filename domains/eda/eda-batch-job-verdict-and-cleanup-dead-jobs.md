---
title: "EDA 工具中途死掉：rc 137／143 的原因、殘留行程、磁碟與 checkpoint 副本"
scope: domains/eda
status: verified
updated: 2026-12-28
tags: [innovus, genus, IMPLIC-22, LMC-02933, SIGKILL, earlyoom, symlink]
---

# EDA 工具中途死掉：原因、殘留行程、磁碟與 checkpoint 副本

## Innovus 死掉或不動：先看 log 最後一段

exit code 137 不等於記憶體不足。

| 線索 | 原因 | 處理 |
|---|---|---|
| `IMPLIC-22`、`LMC-02933`，之後沒有進度，最後 rc 137 | 授權中途掉線，一直重試，撞上自己設的 `timeout -k` | 從最後的 checkpoint 接續 |
| `No more memory`（errno 12） | 真的配置失敗，之後也可能空轉在重取授權 | 看第一個錯，不看最後一個 |
| 突然結束、rc 143，還沒到時限 | 外部送 SIGTERM，常是 earlyoom 這類記憶體保護 | 沒權限讀 syslog 時只能說「像」 |
| `Assertion Failed: InSingleThread`，之後 CPU 0%、卡在 futex | CCOpt 內部錯誤後死結，不會自己退出 | 依 PID 殺掉，換別的 placement |

- 同一主機反覆在同一階段掉授權時，把繞線前的 checkpoint 當必要輸出。
- 監看「log 或 CPU time 有沒有前進」，不要只看程序是否存在。

## SSH 卡在 banner exchange 時，不要重派 job

`Connection timed out during banner exchange` 不能推論 job 已死。一台過載主機 SSH 斷續逾時約 85 分鐘，恢復後多數 job 接著原進度跑完。

- 先攔住「上一步完成就自動開下一個大 job」的派發腳本，不動執行中的程序。

## 殘留行程

- 主 `dc_shell` 被 OOM killer 殺掉後，`common_shell_exec` 子行程與 `tee` 可能變孤兒、繼續佔大量記憶體。用 `pgrep -g <PGID>` 查整組，確認是自己啟動的 job 後 `kill -TERM -- -<PGID>`。
- **log 一直印 `waiting for genus.go`。** Innovus 做 restructure 會起 Genus 輔助程序（`.GenusRestruct_*.log-*`）；Innovus 異常結束後它們變成 PPID 1，持續做 license check、佔記憶體數天。確認父程序已不在，再對整個 process group 送 TERM。

## 磁碟

- 每次 `mktemp` 再 `cp -a` 整份候選、EXIT trap 不刪，會把 tmpfs 的 `/tmp` 塞滿。scratch 放磁碟，由 launcher 的 trap 先保留小型證據（log、rpt、sha256）再刪大檔。

## Checkpoint 副本與 symlink

- `cp -a` 會保留 Innovus checkpoint 內指向原始 LEF／library 的絕對 symlink，在副本裡改那個檔會覆寫原檔。複製後先 `find <副本> -type l`，要改的檔先換成實體檔，再核對原檔雜湊沒變。
- 刪舊實驗目錄前先找指向它的 symlink（`saveDesign` 的 `.dat` 常有）。工具暫存的 symlink 可能指回自己，遞迴複製會一層套一層。

## post-route opt 迴圈被 SIGTERM（exit 143），或結束後不退出

- 症狀：開 SI 的 post-route opt 迴圈跑到第 4～5 輪被 TERM，看起來像有人從外面砍。
- 各次執行時間不同就不是 timeout。該案共同點是單一程序的記憶體已到 56～100 GB，主機約 128 GB 並裝了 earlyoom。earlyoom 的紀錄需要管理權限，所以這是推定，未直接證實。
- 「每台主機只跑一個」擋不住。開跑前看 `MemAvailable` 是否高於預期峰值。
- 做法：迴圈最多 4 輪，每輪改善就 `saveDesign`，被砍後從最佳 checkpoint 接續。最佳結果多半出現在第 1～3 輪。
- 症狀：log 出現 `errno=12`（約 48 GB 時，主機仍有空閒記憶體，上限來源未查明）或收到 `timeout` 的 TERM 後，程序停在 license 重取或結束處理，好幾小時還占著記憶體。
- 做法：`timeout -k 300 <秒數> innovus …`，TERM 後 5 分鐘未結束就 KILL。一般的 `timeout` 只送 TERM。

相關：[eda batch job verdict and cleanup](eda-batch-job-verdict-and-cleanup.md)、[earlyoom freeze before sigkill](../linux/earlyoom-freeze-before-sigkill.md)
