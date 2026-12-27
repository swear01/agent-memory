---
title: "多人主機記憶體被吃光後 SSSD 登入失效：判斷與 cgroup v1 保護"
scope: tools/systemd
status: active
updated: 2026-12-28
tags: [sssd, earlyoom, journald, cgroup, oom, MemoryLimit]
---

# 多人主機記憶體被吃光後 SSSD 登入失效：判斷與 cgroup v1 保護

一台 Rocky 8（cgroup v1、約 250 GiB RAM 加 8 GiB swap）被數個各佔 100 GiB 以上的作業吃光記憶體。SSSD 的 worker 被 watchdog 殺掉，主行程還在，`systemctl` 仍顯示正常；`systemd-journald` 撞上 StartLimit 後停在 failed，日誌停更。結果 SSH 對所有網域帳號回 Access denied，再跳出密碼提示。

## 容易誤判的點

- cgroup v1 下 `MemoryHigh`／`MemoryMin` 不生效，真正的上限是 `MemoryLimit=`。drop-in 同時寫 `MemoryLimit=` 與 `MemoryMax=`，後者給將來的 v2。
- `user.slice` 的合計上限也包含 `user-0.slice`，v1 無法排除子 slice。
- slice 用量貼著上限多半是檔案快取，要看 `memory.stat` 的 `total_rss`。

## 保護設定（約 250 GiB 主機的例子）

- 每人 `user-.slice.d/memory.conf`：200G、`TasksMax=16384`、`CPUWeight=100`；所有使用者合計 `user.slice.d/`：225G。`system.slice` 的 `CPUWeight=200`。
- `sshd.service.d/protect.conf`：`Restart=always`。不要在這裡設負的 `OOMScoreAdjust`，所有使用者的作業都會繼承；sshd 主行程本來就是 -1000。
- `vm.dirty_bytes=4G`、`vm.dirty_background_bytes=1G`，避免按 RAM 百分比累積太多待寫資料。
- `earlyoom -m 5,2 -s 100,100`，不加 `--prefer`，讓它挑最大的行程；自身 `OOMScoreAdjust=-1000`。`vm.swappiness=10`，`vm.min_free_kbytes` 1 GiB。
- `sssd`、`systemd-logind` 和身分服務 `OOMScoreAdjust=-900`，`systemd-journald` -800；用 timer 定期檢查 SSSD 能不能查帳號。

設定後確認 `memory.limit_in_bytes`，重開機再查一次。

相關：[nis sssd login failures](../ssh/nis-sssd-login-failures.md)、[linux silent hang netconsole](../observability/linux-silent-hang-netconsole.md)

私人細節：用 qmd.sh --private 搜尋「記憶體保護 SSSD」
