---
title: 隨機 segfault 與整機卡死：燒機全過仍復發、BERT 解碼、避開可疑 CPU 核心的陷阱
scope: domains/hardware
status: active
updated: 2026-12-29
tags: [linux, cpu, segfault, bert, cpuset]
---

- 逐核測試跑不出來不代表沒問題：合成負載和燒機可能全過，實際負載仍會復發。
- `BERT: [Hardware Error]: Skipped 1 error records` 只是沒印內容，仍是韌體記錄到錯誤的證據。
- BERT 的內容：Intel 平台可用 [intel/crashlog](https://github.com/intel/crashlog) 的 `iclg` 解讀 `/sys/firmware/acpi/tables/data/BERT`。檔案前面補 ASCII `BERR`，再跑 `info`、`decode`、`triage`。沒有 MCA bank 或 APIC ID 時，只能說是硬體層錯誤，不能指到特定核心或 DIMM。

## 暫時避開可疑核心

- 用 systemd 的 `CPUAffinity`，加上 `system.slice`、`user.slice`、`machine.slice` 的 `AllowedCPUs`，並調整 IRQ affinity。這時 `/sys/devices/system/cpu/isolated` 是空的屬正常，比對各 slice 的 `AllowedCPUs`、活動中 slice 的 `EffectiveCPUs` 和新工作 /proc/<PID>/status 的 `Cpus_allowed_list`。PID 1 的 affinity 不等於 `init.scope` 的 cpuset，分開查。
- 改完預設 IRQ mask 仍要逐一核對 `/proc/irq/*/effective_affinity_list`，用 IRQ 編號對照 `/proc/interrupts`。NVMe 佇列可能仍指向已排除的 CPU；工作負載隔離不代表沒有中斷。限頻則逐核比較 `cpufreq/scaling_max_freq` 和 `base_frequency`。
- 不要把中間的核心設成 `online=0`：Bun 的 `os.cpus()` 會拋 `Failed to get CPU information`。
- 隔離後 `docker run --cpuset-cpus <被隔離的核心>` 不報錯，effective cpuset 卻可能變成全部允許的核心，干擾其他工作。派工時直接拿掉該槽，並讀回 effective cpuset。
