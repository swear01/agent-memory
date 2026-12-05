---
title: AIG 暖跑配置峰值要追蹤工作區成長的瞬間
scope: projects/aig-gpu
status: active
updated: 2026-12-05
tags: [AIG, CUDA, VRAM, Nsight]
---

量 GPU 實際配置峰值時，在同一個 CLI 程序重讀輸入再跑一次完整流程。用 Nsight Systems 的 CUDA memory usage trace，逐程序、裝置按時間累加 `CUDA_GPU_MEMORY_USAGE_EVENTS` 的 Device 配置與釋放。NVML 程序採樣另報，包含 CUDA runtime 持有的顯存，也可能漏掉短尖峰。使用自建 pool 時另看 `UsedMemHigh` 和 `ReservedMemHigh`，不要把各 pool 的高水位當成同時發生。

AIG #66 的冷跑峰值在 `refactor -z`，暖跑可在第一次 `rewrite` 建 cut 表時更高。圖的 AND 數即使只波動少量，`WordBuffer::reserve` 先配新區再釋放舊區，兩張全圖 cut 表可同時活約 40 微秒。單看 pass 結束時的保留容量會漏掉這段，毫秒級 NVML 採樣也可能錯過。另一個暖樣本的尖峰出在 claims 成長。降低配置峰值時先拿冷暖事件對照緩衝區生命週期，已失效的工作區可以在排好最後的讀取後先釋放或重用。 [AIG #66](https://github.com/swear01/AIG/pull/66) · [Nsight Systems](https://docs.nvidia.com/nsight-systems/UserGuide/index.html)

即使已在同一個 stream 先排 `cudaFreeAsync`，再排較大的配置，pool 仍可能同時保留新舊兩份 backing pages。Valkyrie 的 `twenty` 在 `refactor -z` 候選區微幅成長時，pool 的保留量約是同時使用量的兩倍，持續約半秒。NVML 程序峰值高而 CUDA 存活配置低時，對照同一時點的 pool `ReservedMemCurrent` 和 `UsedMemCurrent`。對內容已失效的 scratch，只在容量成長時排入舊區釋放並同步，再請求新區。CUDA 預設 release threshold 為零，這個順序在該圖的同機冷暖重跑降低了程序峰值。評估修正時仍要重測整鏈時間。 [AIG #67](https://github.com/swear01/AIG/pull/67) · [CUDA pool 頁面回收](https://docs.nvidia.com/cuda/cuda-programming-guide/04-special-topics/stream-ordered-memory-allocation.html#physical-page-caching-behavior)
