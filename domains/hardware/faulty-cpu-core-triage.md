---
title: 隨機 segfault 與整機卡死：燒機全過仍復發、BERT 解碼、避開可疑 CPU 核心的陷阱
scope: domains/hardware
status: active
updated: 2026-12-28
tags: [linux, cpu, segfault, bert, cpuset]
---

- 逐核測試跑不出來不代表沒問題：合成負載和燒機可能全過，實際負載仍會復發。
- `BERT: [Hardware Error]: Skipped 1 error records` 只是沒印內容，仍是韌體記錄到錯誤的證據。
- BERT 的內容：Intel 平台可用 [intel/crashlog](https://github.com/intel/crashlog) 的 `iclg` 解讀 `/sys/firmware/acpi/tables/data/BERT`。檔案前面補 ASCII `BERR`，再跑 `info`、`decode`、`triage`。沒有 MCA bank 或 APIC ID 時，只能說是硬體層錯誤，不能指到特定核心或 DIMM。

## 暫時避開可疑核心

- 用 systemd 的 `CPUAffinity`，加上 `init.scope`、`system.slice`、`user.slice`、`machine.slice` 的 `AllowedCPUs`，並調整 IRQ affinity。這時 `/sys/devices/system/cpu/isolated` 是空的屬正常，要看 slice 的 `AllowedCPUs`。
- 不要把中間的核心設成 `online=0`：Bun 的 `os.cpus()` 會拋 `Failed to get CPU information`。
- 隔離後 `docker run --cpuset-cpus <被隔離的核心>` 不報錯，effective cpuset 卻可能變成全部允許的核心，干擾其他工作。派工時直接拿掉該槽，並讀回 effective cpuset。
