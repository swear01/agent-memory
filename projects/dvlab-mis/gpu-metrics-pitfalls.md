---
title: DVLab 主機 GPU 監控陷阱（inari、utux）
scope: projects/dvlab-mis
project: dvlab-mis
status: active
created: 2026-12-21
updated: 2026-12-22
tags: [gpu, macos, intel, igpu, ioreg, monitoring, dvlab-mis]
---

- **inari 每程序 GPU 讀數恆為 0。** `powermetrics --show-process-gpu` 與 `TASK_POWER_INFO_V2.task_gpu_utilisation` 在實際負載下恆為 0。`proc_pid_rusage` V6 沒有 GPU time 欄位。都不要用。
- **改用 ioreg 讀 GPU time。** 讀 `ioreg -r -c AGXDeviceUserClient -d 1 -l -w0`，以 `IOUserClientCreator` 的 PID 歸戶，加總 `AppUsage[].accumulatedGPUTime`（ns，免 root）。若 client 有頂層 `accumulatedGPUTime`，只取頂層，不可疊加。
- queue 釋放後該筆會消失，總和會倒退。差分要逐筆處理，或重設基準。
- **GPU 記憶體。** 用 `task_name_for_pid` + `TASK_VM_INFO` 的 `ledger_tag_graphics_footprint`，先檢查 count。一般帳號只讀得到自己的程序，root 幾乎全部可讀。
- inari 無開發工具，測試程式在 Mac 編好再 scp 過去。
- **iGPU 監控。** inari、utux 的 GPU 都走 agent AMP（`applegpu`、`applegpuproc`、`intelgpu`），JSON 以 `unified: true` 標示共用記憶體。使用率拿不到時留白，不報 0%。
- inari 只更新 AMP 時，改 `/opt/glances-venv/dvlab-glances.conf` 後 `kickstart`（即 `launchctl kickstart -k system/tw.dvlab.glances`）即可，不必重跑整支 installer。
- agent 重啟後第一筆的 CPU 可能是 0%，而各核心是 100%。下一輪再判讀。
- **utux GPU 負載測試指令。** utux（UHD 770、i915）不要用 `gltestsrc ! fakesink sync=false`：指令會無限堆積，曾因此觸發 GPU hang 與 rcs0 reset（自行恢復）。
- 改用 `framerate=60/1 ! gldownload ! video/x-raw ! fakesink sync=true` 加 `timeout`。不加 `gldownload` 時，指令不會真的送到 GPU，讀數恆為 0。
