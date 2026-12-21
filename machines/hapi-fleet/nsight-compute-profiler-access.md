---
title: Nsight Compute 單一帳號授權（ERR_NVGPUCTRPERM）
scope: machines/hapi-fleet
project: hapi
status: active
created: 2026-08-22
updated: 2026-12-22
tags:
  - nsight-compute
  - ncu
  - nvidia
  - ERR_NVGPUCTRPERM
  - profiler
  - acl
---

# Nsight Compute 單一帳號授權

- 遇到 `ERR_NVGPUCTRPERM`，或手動重載驅動後 ncu 權限失效時，用 su_ 管理入口執行 `sudo systemctl start nvidia-profiler-swear01.service`。
- 服務檔是 `/etc/systemd/system/nvidia-profiler-swear01.service`，已在 athena、valkyrie、cthulhu、mazu（driver 620.70.10）啟用。
- 服務會檢查 swear01 的 UID 1058，動態取得 profiler-device minor，設定 DeviceFileModify 為 0，並給該 UID 讀取 ACL。保留 RmProfilingAdminOnly=1。
- 重跑服務後 ACL 會保留。驗證方式：以一般帳號跑 ncu，確認能讀到 SM throughput、DRAM bytes/s 和 long scoreboard stall 等計數器。
- 重開機後尚未驗證。
- Zeus 的驅動是 580，沒有此節點，維持原設定。
- 背景說明：[NVIDIA R610+ 權限說明](https://developer.nvidia.com/nvidia-development-tools-solutions-err_nvgpuctrperm-permission-issue-performance-counters)。
