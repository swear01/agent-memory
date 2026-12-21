---
title: AIG GPU kernel stack frame 會佔常駐顯存
scope: projects/aig-gpu
status: active
updated: 2026-12-22
tags: [AIG, CUDA, stack, local-memory, VRAM]
---

NVML 比 CUPTI 高出約 1.45 GiB、且與圖大小無關時，先查 kernel 的 local memory。

- CUPTI 與自己包的配置紀錄都看不到 runtime 為 stack frame 常駐的區塊。
- `evaluate_refactor_roots` 每執行緒 frame 約 8.7 KiB。
- `cuobjdump --dump-resource-usage` 可列出各 kernel 的 frame。
- 依 cut 葉數縮小暫存陣列，大圖 refactor 結束後同步，再把 `cudaLimitStackSize` 設回進入時的值。
- 這樣 twenty 的 NVML 從 7710 降到 6426 MiB，暖跑不變。
- `cudaDeviceSetLimit(cudaLimitStackSize)` 即使設回相同的值也要約 8 ms，下一次 launch 還會再長一次。
- 與其事後還原上限，不如把最大的 kernel frame 縮到其他 kernel 已保留的大小以下（用 `cuobjdump --dump-resource-usage` 列 frame）。
- 更改共用 ISOP 時，分別量 `refactor` 和 `dcrefactor` 的編譯資源與 NVML。
- 演算法堆疊縮短不保證兩種 CUDA 實例的 thread frame 都縮小。
- 用 `cuobjdump --dump-resource-usage` 比對相同變數數、候選容量與稀疏模式的 `evaluate_refactor_roots`。
- 在 RTX 4090、CUDA 13.5 上，[兩變數直接解](https://github.com/swear01/AIG/commit/3af0de67a6d04b966d29a6033f998b16f86bac94) 讓一般實例的 frame 減 128 B，含 don't-care 的實例增加 112 B。
- 兩條路的 cudaMalloc 工作區都不變。
- 確認熱點改動生效時，要檢查 Ninja 是否真的重編了 `refactor.cu`，它經由 `window.hpp` 間接引用 `factor.hpp`。
