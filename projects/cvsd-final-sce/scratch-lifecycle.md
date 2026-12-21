---
title: CVSD SCE 票的暫存目錄規則與 launcher
scope: projects/cvsd-final-sce
status: verified
updated: 2026-12-22
---

CVSD SCE 的新票照這條規則用暫存目錄；已在跑的票在交接點補上。使用者授權了這個根本作法（「你可以治本就好」），但授權不包含清除 cthulhu /tmp 現有的 sce* 目錄。

## /tmp 被撐滿（cthulhu 的 /tmp 100%，大量 /tmp/sce* 目錄）
- 症狀：cthulhu 的 /tmp（tmpfs）滿到 100%，有大量 /tmp/sce* 目錄。valkyrie 也有 *-qmd.* 複本。
- 成因：每次實驗都在 /tmp mktemp 一個目錄，cp -a 整份候選（gds、vcd、def、sdf），但 EXIT trap 不刪。
- 做法：
  1. 工作目錄放磁碟（/var/tmp 或 ~/.local/state），不放 /tmp。
  2. 生命週期交給 launcher。結束時同一個 trap 先把證據小檔（sha256、log、rpt、txt、csv、md、tcl、sdc、f，≤5 MiB）留到證據目錄並寫 EVIDENCE.sha256，再刪掉 scratch 和其中的大檔複本。
  3. 基準輸入用唯讀 hardlink 或 symlink 引用，不用 cp -a。VCD/FSDB 只 dump 需要的區段，跑完即刪。

## Launcher 用法
- 位置：CVSD repo 的 `tools/sce-run/sce-run.sh`（branch main-codex）。
- 用法：`sce-run.sh -t TICKET [-e EVID] [-r REF]... [-k] -- CMD`。
- 它會把 TMPDIR 設到 scratch/tmp，並在 CMD 內提供 $SCE_WORK、$SCE_EVID 與 $SCE_WORK/ref/* 三個位置。

## 機器：不要派到 zeus
- zeus 已停用（使用者指示）。SCE 新票不得派到 zeus；改用 valkyrie、mazu、athena、cthulhu（cthulhu 的工作目錄放 /var/tmp）。

## 舊 /tmp 證據的位置
- valkyrie 舊 SCE 證據已搬到 /var/tmp/valkyrie-tmp-archive-20261130/<name>，清單在 MOVED.list。第二輪搬入同一 archive，清單在 MOVED2.list，同名項目加 .dup2 後綴。原位置沒有 symlink。
- cthulhu 舊項在 /var/tmp/cthulhu-tmp-archive-20261130/<name>，清單在 MOVED.list，沒有 symlink。
- 台帳引用 valkyrie:/tmp/<name> 時，把前綴換成 archive 路徑。

## DC 失敗後殘留進程（約 24GB 佔用，scratch 已刪）
- 症狀：OOM（earlyoom）殺掉主 dc_shell 後，它的 dcfarm 子程序（common_shell_exec）和 tee 變成孤兒，掛到 session leader 上，仍佔用約 24GB，而 scratch 已被刪除。
- 處理：任何 DC 失敗後，用 `pgrep -g <PGID>` 查整組，再用 `kill -TERM -PGID` 殺整組，不只殺主 PID。
- DC 執行要掛上 tools/sce-run/dc-watch.sh DC_LOG DC_PGID EVID；它在 SCL-200／SYNDB-30 時對整組送 TERM。
- 單一模組的區域跑法：tools/sce-area/run.sh <tree> <partition>。

## APR job 與共享 run.sh 被原地覆寫
- 症狀：Bash 在子程序結束後出現 `46: command not found`、退出碼 127。原因是 SCE381 曾在 Innovus 執行中用 `Path.write_text` 原地覆寫共享腳本，Bash 從舊位移讀到半行。
- 每個 APR job 啟動前，把 Bash launcher 複製到該 job 的工作目錄，從副本執行並保留到結束。
- 要更新共享的 `run.sh` 時，把新版寫入同目錄的新檔，再用 `mv` 原子替換；已啟動的 Bash 會繼續讀舊 inode。
- 遇到上述症狀時，先查 Innovus 原生日誌的 routed 完成標記，及同一工作目錄的 `DBS/pr`、`DBS/pr.dat`。若標記存在且 checkpoint 能還原，就從該 DB 接續 trim 與 G2。
