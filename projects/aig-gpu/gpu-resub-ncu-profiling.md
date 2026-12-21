---
title: AIG GPU resub 寬 cut 初篩的 Nsight Compute 取樣與佔用判讀
scope: projects/aig-gpu
status: active
updated: 2026-12-22
tags: [AIG, CUDA, resub, Nsight, profiling]
---

用 Nsight Compute 查寬 cut 初篩時，即使驅動顯示 `RmProfilingAdminOnly: 1`，也要先實跑確認能否取樣。

- 實跑指令：`ncu -k evaluate_resub_roots -c 1 --section SpeedOfLight --section SchedulerStats --section WarpStateStats --section SourceCounters`。
- 只看暫存器推得的理論 occupancy 會高估 [0e3b749](https://github.com/swear01/AIG/commit/0e3b749e64f8fe73d510099639b4e37e57d9016e) 的 K12 N2，程式為了減少快取壓力主動少開一個 block。
- 應用實際 grid 與每個 SM 的 warp 容量核算 occupancy。
- 若 long scoreboard 佔比高，以同旗標加 `-lineinfo` 編譯目標模組，比對 `cuobjdump -sass` 的指令。
- 從 `ncu -i <report> --page source --print-source cuda,sass --csv` 按指令偏移彙整 `stall_long_sb`，排除原始碼小計列。
- 跨程序比對先把跳躍目標換成相對位址。
- netcard、leon3 與 6s299b685 的初篩都指向 `Window::probe`，但真值表與 inner_index 的比重差異大。
- 取樣時要標出等待資料的指令，沿相依關係回查載入點。
- 另量未插樁暖跑，確認實際收益。
