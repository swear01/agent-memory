---
title: "Nsight 報 ERR_NVGPUCTRPERM：只開放給單一帳號，或請管理者代跑"
scope: domains/gpu
status: active
updated: 2026-12-28
tags: [nsight-compute, ncu, nvidia, ERR_NVGPUCTRPERM, acl]
---

# ERR_NVGPUCTRPERM：只開放給單一帳號

**症狀：** 一般帳號跑 `ncu` 回 `ERR_NVGPUCTRPERM`；或原本能用，重載 NVIDIA 驅動後又失效。

**做法（driver 620.70.10 驗證過）：** 不必對所有人開放。保留 `RmProfilingAdminOnly=1`，由 root 的 systemd oneshot service 做三件事：

1. 核對目標帳號的 UID。
2. 動態查出 profiler 裝置的 minor，不要寫死。
3. 把 `DeviceFileModify` 設為 0，再只給該 UID 讀取 ACL。

重載驅動後重跑這個 service。

**檢查：** 用該一般帳號跑 `ncu`，要讀得到 SM throughput、DRAM bytes/s、long scoreboard stall 等計數器。

**例外：** driver 580 沒有這個裝置節點，不適用。重開機後是否自動生效尚未驗證。

背景：[NVIDIA R610+ 權限說明](https://developer.nvidia.com/nvidia-development-tools-solutions-err_nvgpuctrperm-permission-issue-performance-counters)

私人細節：用 `qmd.sh --private` 搜尋「GPU 維護 驅動」。

## 不能改主機設定時

`nsys --gpu-metrics-devices` 也會回同一個錯誤（Insufficient privilege）。請管理者單次代跑 `nsys profile ...`；`NVreg_RestrictProfilingToAdminUsers` 是全機安全設定，不要為一次量測放寬。

## 分享 profile 前

nsys／ncu 原始檔（`.nsys-rep`、匯出的 `.sqlite`）會記錄**整台機器**的程序命令列與環境變數，不只自己的程式，可能含 secrets。只分享整理後的 CSV。
