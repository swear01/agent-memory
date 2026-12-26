---
title: Athena 2026-10 起反覆 freeze、CPU 20/22 異常與 BERT 硬體錯誤
scope: machines/athena
machine: athena
status: investigating
confidence: medium
created: 2026-11-24
updated: 2026-12-26
tags: [kernel, freeze, bert, hardware, raptor-lake]
---

# Athena freeze：分開辨認 preempt_count、硬體與 watchdog

## 目前決定與 CPU 20–23 隔離

- 2026-12-21 同日再次當機後，使用者要求關閉 CPU 20–23 這個 E-core 簇，athena 的實驗不得使用。尚未決定換零件；下次復發先補紀錄，再由使用者評估送修。
- 隔離沿用 P-Core 0（CPU 0–1）的機制，但不設 `online=0`。以偽造的 `/proc/stat`、`/proc/cpuinfo` 測過，Bun 1.4.4 的 `os.cpus()` 仍會失敗。
- 目前設定：`CPUAffinity` 與三個 slice 的 `AllowedCPUs` 為 `2-19 24-31`；script 把 0–1、20–23 鎖在各自的 `base_frequency`；IRQ mask 為 `ff0ffffc`。
- 已驗證沒有 userspace 執行緒可排到 20–23。重開機後的自動套用還沒驗。
- 原檔備份在 athena `/var/backups/athena-ecluster-quarantine-20261221/`。

## 派工陷阱

- 隔離後 `docker run --cpuset-cpus 20-23` 不會報錯，effective cpuset 會變成 `2-19,24-31` 全部核心，干擾其他槽。
- athena 派工要直接拿掉該槽，只用 16–19、24–27、28–31。

## 復發與證據

- 2026-12-21 約 13:37 整機卡死（uptime 14 天，四個 aig-lab 容器佔滿 CPU 16–31）。journal 直接中斷，無 panic、vmcore、pstore，重開後 BERT 有 1 筆。當時 P-Core 0 降頻隔離有生效，`softirq: huh` 為 0，所以只處理 CPU 0/1 不足以避免 freeze。
- 同日約 16:35:32 journal 再次中斷（uptime 約 3 小時），無 panic、pstore、BERT。該次開機的 85 筆 segfault 全在這個簇：CPU 22 有 42、CPU 20 有 31、CPU 21 有 12。16:37 重開後，journal 又在 16:40:04 無關機紀錄地中斷，16:41 再開機；分不出是人工 reset 還是又當機。
- 16:35 那次的證據在 athena `/var/tmp/athena-freeze-20261221-1635/`。13:37 那次與之前的證據在 mazu 本機 `/var/tmp/athena-freeze-20261221/`，含 kernel log、BERT 原始檔、測試程式、`sonnet258.txt`、`astra2/report.md`。
- 2026-12-26 上午 aig-lab `relay_shallow` 在 athena 四次異常結束（SIGSEGV 或 stack smashing）。其中三次確定在容器 cpuset `16-19,24-31` 內，不是 20–23，也沒有漂移；一次是未修改的舊引擎。同題同種子在 mazu 重跑 90 次（45 次為 ASan/UBSan 版）都正常。這和 20–23 以外也有問題相符，但尚未證實：之後 athena 同樣核心再跑一百多次沒有復發。
- 同日 kernel log（由另一 session 以管理員權限查）：abc segfault 77 次、`relay_shallow` 1 次（CPU 27）。核心分布為 24×24、27×15（含後者）、26×12、16×10、18×8、19×5、28×3；同一 cpuset 的 17、25、29、30、31 為 0。
- 同樣 15 題、同一映像檔：athena 796 組有 51 組出現 abc 異常，mazu 105 組為 0（種子大多不同），mazu 另 452 組別的題目也是 0。支持 16–19、24–28 也不穩，但沒有同輸入跨機重播，尚未證實是硬體。使用者已要求篩選改用其他機器。

## 判斷是否為 CPU 20/22 的樣態

- CPU 20、22 可疑。12-07 到 12-21 的 1,559 筆標有 CPU 的 segfault 中，CPU 22 有 1,024 筆、CPU 20 有 286 筆，同 cpuset 的 21、23 只有 11、6 筆，同款 valkyrie 全機 15 筆。
- 171 個（程式, 偏移）中 141 個只出現在 20/22，含系統 python3。一般程式 bug（如 abc `e03ab5`）則平均散在各核。集中在 20/22 才算這個樣態。
- 12-20 凌晨有實驗把同一程式在四核各跑 3 次，只有 CPU 22 三次全部 segfault。
- 判讀方法：復發後先跑 `journalctl -k -b -1 | grep -oE "likely on CPU [0-9]+" | sort | uniq -c | sort -rn`，再看同一偏移是否散在多核。
- athena CPU 20–23 跑出的結果若沒有獨立驗證，要當成可能算錯。

## BERT 與記憶體

- 用 [intel/crashlog](https://github.com/intel/crashlog) 的 `iclg` 解讀 BERT：檔案前面補 ASCII `BERR`，再跑 `info`／`decode`／`triage`。
- 結果：PMC 原因為 uncorrectable machine check 加 external trigger，另有手動 reset 的 SYSRST，沒有 MCA bank 或 APIC ID。能證明是硬體層錯誤，不能指到特定核心或 DIMM。
- 四條雙 Rank DIMM 跑 4200 MT/s，高於 Intel 對此配置的 3600。但 valkyrie、cthulhu 也是四條雙 Rank 跑 4200 而沒有這個樣態，所以記憶體速度不像單獨主因，仍可能是 athena 的餘裕較差。

## 尚未證實

- 重開後用合成負載和同一支 `rs2`、同種子在 20–23 重播都沒有重現。
- 核心出錯與整機 freeze 的關聯沒有直接證據。記憶體、主機板未排除。
- 單機 CPU／RAM／主機板仍待隔離。Raptor Lake Vmin 只是候選。復發也不能直接判 Core 1 同樣退化。

## 既有診斷

- 用 `su_athena` 查 previous-boot journal、pstore、`/var/crash`。
- 非正常結束前曾出現 `softirq: huh, entered softirq 7 SCHED ... preempt_count`，與 idle scheduler（`_nohz_idle_balance`）panic 指紋相近。歷史上可辨識的異常集中在 P-Core 0 的 CPU 0–1，但 `softirq: huh` 本身沒有 caller CPU。
- 整機卡死時 `oops=panic panic=10` 與 `kexec_crash_loaded=1` 都不會觸發 dump，只能由現場 reset。
- 新開機的 `BERT: [Hardware Error]: Skipped 1 error records` 是韌體證據。未印完整內容不代表沒有硬體錯誤。保留 `/sys/firmware/acpi/tables/data/BERT`，以同級主機和不同負載交叉驗。
- 全核 stress 曾過，但 Innovus 的部分核心高頻負載仍復發。不能用送修歸還或滿載燒機當作修好。
- 既定隔離順序為離線 MemTest86，再以授權硬體交叉驗證或保固，避免切換現役主機時無法保存的工作。
- 維修順序：BIOS 用 Intel Default Settings、關 XMP、DDR5 降到 3600 → 離線 MemTest86 至少四輪 → 仍復發就換 CPU 或送保 → 最後才查主機板與供電。
- 每次復發先另存 BERT 與前次開機 journal，避免被下次覆蓋。送修附件清單在報告的「維修與過渡」。

## P-Core 0（CPU 0–1）的 11 月機制

- CPU 0 是 BSP。下線 CPU 1 曾使 Bun `os.cpus()[0].times` 拋 `ERR_SYSTEM_ERROR: Failed to get CPU information` 並讓 HAPI restart loop，所以維持 CPU 0–1 在線。
- 機制：`/etc/systemd/system.conf.d/pcore0-quarantine.conf` 設 `CPUAffinity=2-31`；`init.scope`、`system.slice`、`user.slice`、`machine.slice` 的 `AllowedCPUs=2-31` 讓 userspace 避開 P-Core 0。`athena-pcore0-quarantine.service` 及 `/usr/local/sbin/athena-pcore0-quarantine.sh` 將 CPU 0–1 的 `scaling_max_freq` 設 3.0 GHz、EPP power，`default_smp_affinity=fffffffc` 及可搬 IRQ 避開。現值見上方 CPU 20–23 隔離。
- 驗 CPU frequency／affinity、HAPI 及負載下是否再現。短時無 softirq 不證明已修好。
- 回復 affinity／quarantine：先確認原檔、drop-in 與 slice 沒有後來的有效調整，再依收據停該 service、撤專用檔案和四個 unit 的 `AllowedCPUs`，最後 daemon-reload。

## 其他噪音

- 對於共享 NFS 的 `user@1075` 抖動和 `fusermount3` denials，另查 Zeus-only user units 的 `ConditionHost`、殘留 firmware notifier 和 `swear02` linger。這些修法只修好日誌雜訊，沒有證明能消除 freeze。

## iTCO watchdog

- 見 [itco-watchdog.md](itco-watchdog.md)。
