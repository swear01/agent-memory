---
title: Cthulhu 核心 double fault 與 kdump 取證
scope: machines/cthulhu
status: active
updated: 2026-12-11
tags: [cthulhu, kernel-panic, double-fault, pstore, kdump, vmcore]
---

Cthulhu 失聯後若由現場手動重開，先用 `ssh su_cthulhu` 檢查 `sudo -n journalctl -k -b -1`、`/var/lib/systemd/pstore/` 和本機 `/var/crash/`。Journal 可以早於真正的 panic 停止，EFI pstore 仍可能留有最後的核心訊息。

- 2026-12-11 13:25 EFI pstore 記下 Linux `7.0.0-43-generic` 在 `task_dump_owner` 的 double fault。當時正處理 `ps` 查詢，核心堆疊指標落在無效位址。這定位了 panic 發生的位置，堆疊指標失效的起因仍未知。事發前仍有約 95 GiB 可用記憶體。14:28 為人工重開。12/2 的 Innovus 記憶體耗盡另見 [[oom-freeze-2026-12-02]]。
- 當時已有 `crashkernel` 保留記憶體，但 `kdump-tools.service` 顯示 active 時，`USE_KDUMP` 仍是 0。之後將 `/etc/default/kdump-tools` 設為 `USE_KDUMP=1`，用 `sudo -n kdump-config load` 在原 boot 載入。Ubuntu 套件會同時設 `kernel.panic_on_oops=1`。
- 驗證以 `sudo -n kdump-config show` 的 `ready to kdump` 和 `/sys/kernel/kexec_crash_loaded=1` 為準。已確認本機 ext4 的 `/var/crash` 是目標，尚未觸發測試 panic 或驗證實際寫出 vmcore。傾印留在受控本機儲存。

[Ubuntu kdump 文件](https://ubuntu.com/server/docs/how-to/software/kernel-crash-dump/)
