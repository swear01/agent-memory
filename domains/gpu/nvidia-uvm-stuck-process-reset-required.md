---
title: "NVIDIA：CUDA 程序殺不掉、GPU Recovery Action: Reset"
scope: domains/gpu
status: active
updated: 2026-12-28
tags: [gpu, nvidia, xid, uvm, sigkill, reboot]
---

**症狀：** RTX 4090 先報 `Xid 119`（GSP RPC timeout）或 `Xid 175`（GPU memory subsystem timeout），接著 `Xid 154`（GPU Reset Required）。之後 CUDA 程序 CPU 100%、狀態 `R`，連 root 的 SIGKILL 也停不掉，`/proc/<pid>/stack` 停在 `uvm_*`。

- `nvidia-smi -q` 的 `GPU Recovery Action` 是 `Reset`。這時 pstate 仍可能顯示 `P0`，不能當成正常。修好後應為 `None`。
- 一般帳號查到「0 筆 Xid」不算數：不在 `adm` 或 `systemd-journal` 群組時，`journalctl -k` 只顯示自己的訊息，`dmesg` 又被 `dmesg_restrict=1` 擋住。要用管理權限查。
- driver 620.70.10 的單張 4090 上，`nvidia-smi --gpu-reset -i <bus id>` 和 `nvidia-smi -r bus -i <bus id>` 都回 `Not Supported`，只能重開機。
- 安排能看到主控台、能切整機電源的時段。曾有一次遠端 `systemctl reboot` 後十分鐘以上 ping 和 SSH 都沒回應。
- 事先確認有沒有遠端斷電的方法：`lspci -vv` 看插槽的 `PwrCtrl`、`HotPlug`，查 ACPI 有無 `_PR3`、主機板有無 BMC。都沒有時，PCIe `remove`／`rescan` 只改變核心的裝置辨識，不會替卡片斷電。Wake-on-LAN 要先實測。

若是自己的 kernel 觸發，見 [CUDA 只在某些 GPU 卡死](cuda-debug-profiling-pitfalls.md)。要保留當機前最後的訊息，見 [netconsole](../../tools/observability/linux-silent-hang-netconsole.md)。錯誤碼見 [NVIDIA 事件目錄](https://docs.nvidia.com/deploy/gpu-operational-events/620/event-catalog.html)。

私人細節：用 `qmd.sh --private` 搜尋「GPU 程序殺不掉」。
