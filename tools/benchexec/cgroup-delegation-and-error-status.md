---
title: BenchExec：cgroup 檢查通過仍失敗、委派後仍缺 cpuset，與幾秒就結束的 ERROR
scope: tools/benchexec
status: active
updated: 2026-12-28
tags: [benchexec, cgroup-v2, systemd-run, cpuset, cpachecker, sv-comp]
---

# BenchExec：cgroup v2 委派與 ERROR

環境：BenchExec 3.34、Ubuntu 22.04、systemd 249、一般帳號（2026-04）。

## 報 cpuset／cpu／memory 不可用

一般 shell 跑 `python3 -m benchexec.check_cgroups` 失敗，不代表管理員沒設好；加上第 1 點的 `systemd-run` 前綴再查。

1. **檢查通過、benchexec 卻失敗：scope 裡多了一個 shell。** 用 `systemd-run --user --scope --slice=benchexec -p Delegate=yes bash -c …` 時，BenchExec 發現 cgroup 內有別的程序就不建子 cgroup。`bash -c '…; benchexec …'` 改成 `bash -c '…; exec benchexec …'`。
2. **父層只開了部分 controller。** `benchexec.slice/cgroup.subtree_control` 要同時有 `cpuset`、`cpu`、`memory`、`pids`。
3. **`user@.service` 已是 `Delegate=yes` 仍缺 cpuset**（systemd issue #18293）。訊息說 Linux 6.6 起預期修好，但 6.8 上仍看到。它會印出要 root 執行的指令，重開機後可能消失；執行後是否通過未驗證：

   ```bash
   echo +cpuset | sudo tee /sys/fs/cgroup/user.slice/user-<UID>.slice/user@<UID>.service/cgroup.subtree_control
   ```

- 修復腳本用 `sudo` 跑時，`id -u` 變成 0，會去寫不存在的 UID 0 user service。用 `SUDO_UID` 取得原本的使用者；`sudo su -` 之後通常沒有它。
- 不必裝 `pystemd`（編譯要 `libsystemd-dev`），手動 `systemd-run` 可代替。`--no-container` 只避開 overlay 問題，不解決 cgroup。
- `Unable to find pqos_wrapper` 只是 INFO。

## 每題 3～6 秒就 `ERROR`

多半是工具沒跑起來，不是驗證答案；工具的 `Invalid configuration` 也只顯示成 `ERROR`。從 log 取一題的完整指令直接跑，看到 `Verification result:` 才回到整批。

- 核對 `results.txt` 裡實際的記憶體上限。命令列 `-M` 會蓋掉 XML 的 `memlimit`，但工具自己的 `-heap` 不會跟著變（實例：`-M 4GB` 配 `-heap 6000M`）。
- CPAchecker 4.2.2 需要 Java 21。沒有 root 時把 Temurin JDK 解壓到自己的目錄，設定 `JAVA_HOME` 和 `JAVA`。ARM 上的 solver 問題見 [aarch64 上沒有 MathSAT](../cpachecker/aarch64-without-mathsat.md)。

## 其他

- 任務的 `.yml` 沒有指定的 property 時，BenchExec 略過該題、不報錯。跑完要核對題數。
- 現成的 `table-generator -x` 設定檔可能寫死結果路徑，輸出在別處時直接對 `*.xml.bz2` 跑。
