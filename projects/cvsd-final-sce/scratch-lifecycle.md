---
title: CVSD SCE 票的暫存目錄規則與 launcher
scope: projects/cvsd-final-sce
status: verified
updated: 2026-12-05
---

CVSD SCE 的新票照這條規則用暫存目錄；已在跑的票在交接點補上。這是 2026-11-30 使用者授權的根本作法（「你可以治本就好」），授權範圍不包含清除 cthulhu /tmp 現有的 sce* 目錄。

起因：cthulhu 的 /tmp（tmpfs）因 206 個 /tmp/sce* 目錄（45.9G）滿到 100%，valkyrie 也有 22G 的 *-qmd.* 複本。兩邊的成因相同：每次實驗都在 /tmp mktemp 一個目錄，cp -a 整份候選（gds、vcd、def、sdf），EXIT trap 卻不刪。

1. 工作目錄放磁碟（/var/tmp 或 ~/.local/state），不放 /tmp。
2. 生命週期交給 launcher。結束時同一個 trap 先把證據小檔（sha256、log、rpt、txt、csv、md、tcl、sdc、f，≤5 MiB）留到證據目錄並寫 EVIDENCE.sha256，再刪掉 scratch 和其中的大檔複本。
3. 基準輸入用唯讀 hardlink 或 symlink 引用，不用 cp -a。VCD/FSDB 只 dump 需要的區段，跑完即刪。

Launcher 在 CVSD repo 的 `tools/sce-run/sce-run.sh`（branch main-codex），用法：`sce-run.sh -t TICKET [-e EVID] [-r REF]... [-k] -- CMD`。它會把 TMPDIR 設到 scratch/tmp，並在 CMD 內提供 $SCE_WORK、$SCE_EVID 與 $SCE_WORK/ref/* 三個位置。

機器（2026-11-30 使用者指示）：zeus 停用，SCE 新票不得派到 zeus；改用 valkyrie、mazu、athena、cthulhu（cthulhu 的工作目錄放 /var/tmp）。

- 11/30: when earlyoom/OOM kills the main dc_shell, its dcfarm child (common_shell_exec) and tee orphan to the session leader and keep holding ~24GB against a deleted scratch. After any DC failure, check `pgrep -g <PGID>` and kill the whole group (`kill -TERM -PGID`), not just the main PID.
- 11/30: valkyrie /tmp old SCE evidence (6,357 items) moved to /var/tmp/valkyrie-tmp-archive-20261130/<name> (list MOVED.list), no symlinks left. When a ledger cites valkyrie:/tmp/<name>, swap the prefix to that archive.
- 11/30 second pass: valkyrie /tmp items also in the same archive via MOVED2.list (name clashes suffixed .dup2); cthulhu /tmp old items in /var/tmp/cthulhu-tmp-archive-20261130/<name> (MOVED.list), no symlinks.
- 11/30: DC runs must attach tools/sce-run/dc-watch.sh DC_LOG DC_PGID EVID (main-codex 6d4a0e2); it TERMs the group on SCL-200/SYNDB-30. A license blip at 03:45 left the DesignWare key unrecovered and a 0693f91 run finished GTECH-only. Per-module area: tools/sce-area/run.sh <tree> <partition>.

每個 APR job 啟動前，把 Bash launcher 複製到該 job 的工作目錄，從副本執行並保留到結束。若須更新共享的 `run.sh`，將新版寫入同目錄的新檔，再用 `mv` 原子替換；已啟動的 Bash 會繼續讀舊 inode。SCE381 曾在 Innovus 執行中用 `Path.write_text` 原地覆寫共享腳本；子程序結束後，Bash 從舊位移讀到半行，出現 `46: command not found`、退出碼 127。

遇到這個症狀，先查 Innovus 原生日誌的 routed 完成標記及同一工作目錄的 `DBS/pr`、`DBS/pr.dat`。若標記存在且 checkpoint 能還原，就從該 DB 接續 trim 與 G2。SCE381 已用兩個中斷的 job 驗證此續跑方式。
