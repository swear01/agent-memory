---
title: "讀取 Apple Silicon 與 Intel iGPU 使用率的陷阱"
scope: tools/observability
status: active
updated: 2026-12-28
tags: [gpu, macos, apple-silicon, intel, i915, ioreg, powermetrics]
---

# 讀取 Apple Silicon 與 Intel iGPU 使用率的陷阱

## Apple Silicon 每程序 GPU

- `powermetrics --show-process-gpu` 與 `TASK_POWER_INFO_V2.task_gpu_utilisation` 在實際負載下恆為 0；`proc_pid_rusage` V6 沒有 GPU time 欄位。都不要用。
- 改讀 `ioreg -r -c AGXDeviceUserClient -d 1 -l -w0`：用 `IOUserClientCreator` 的 PID 歸戶，加總 `AppUsage[].accumulatedGPUTime`（ns，免 root）。client 有頂層 `accumulatedGPUTime` 時只取頂層，不可疊加。
- queue 釋放後該筆會消失，總和會倒退。差分要逐筆處理，或重設基準。
- GPU 記憶體：`task_name_for_pid` 加 `TASK_VM_INFO` 的 `ledger_tag_graphics_footprint`，先檢查 count。一般帳號只讀得到自己的程序。

- 監控 agent 重啟後第一筆的 CPU 可能是 0%，而各核心是 100%，下一輪再判讀。

## Intel iGPU（i915）負載測試

- 不要用 `gltestsrc ! fakesink sync=false`：指令會無限堆積，曾觸發 GPU hang 與 rcs0 reset。
- 改用 `framerate=60/1 ! gldownload ! video/x-raw ! fakesink sync=true` 加 `timeout`。不加 `gldownload` 時指令不會真的送到 GPU，讀數恆為 0。

相關：[glances metrics accuracy](glances-metrics-accuracy.md)

私人細節：用 qmd.sh --private 搜尋「GPU 監控陷阱」
