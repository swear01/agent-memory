---
title: Linux kernel panic 後判讀 journal、pstore：堆疊損壞時能信什麼
scope: tools/processes
status: active
updated: 2026-12-28
tags: [kernel-panic, pstore, kdump, softirq]
---

主機失聯又重開後，先看 `journalctl -k -b -1` 和 `/var/lib/systemd/pstore/`。判讀時注意：

- 堆疊已損壞時，只採信完整的外層 frame（例如 `sched_balance_update_blocked_averages → sched_balance_softirq → timer IRQ`）。壞掉的內層 frame 不能定根因，兩台機器指紋相似也不能說是同一根因。
- `always_kmsg_dump=N` 時，pstore 留下的不是正常關機的記錄。
- 下次要拿到 vmcore，先確認 kdump 真的待命（`cat /sys/kernel/kexec_crash_loaded` 為 1）。

私人細節：用 `qmd.sh --private` 搜尋「SCHED_SOFTIRQ pstore」
