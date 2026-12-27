---
title: CUDA 顯存峰值：抓短尖峰、找最小需求與 OOM 的真正原因
scope: domains/gpu
status: active
updated: 2026-12-28
tags: [CUDA, VRAM, Nsight, memory-pool, OOM]
---

## 怎麼量

- 用 Nsight Systems 的 CUDA memory usage trace，逐程序、裝置按時間累加 `CUDA_GPU_MEMORY_USAGE_EVENTS` 的 Device 配置與釋放。
- NVML 取樣會漏掉短尖峰：同一程式 200 ms 取樣 13,006 MiB，20 ms 是 13,802 MiB。和別的程式比時，量法和取樣間隔都要相同，不要拿 CUPTI 比 NVML。
- 緩衝區按剩餘顯存配置時，二分搜尋「仍能完成且輸出相同的最小顯存」；下限附近可能不單調，多試幾點。

## 常見原因

- **成長時新舊兩份同時存活。** `reserve` 先配新區再放舊區，兩份可只並存幾十微秒。內容已失效的工作區，先釋放再配置。
- **pool 保留兩份 backing pages。** 同一 stream 先排 `cudaFreeAsync` 再配較大區塊，pool 仍可能同時持有新舊頁面。比對同一時點的 `ReservedMemCurrent` 和 `UsedMemCurrent`。只在成長時排入釋放並同步，再請求新區。[頁面回收](https://docs.nvidia.com/cuda/cuda-programming-guide/04-special-topics/stream-ordered-memory-allocation.html#physical-page-caching-behavior)
- 與輸入大小無關的固定差額，見 [kernel stack frame](cuda-kernel-stack-frame-vram.md)。

## OOM

- **thrust 的暫存不走自建 pool。** `thrust::device` 的 sort／scan 直接向驅動要暫存，pool 有空間仍會丟 `bad_alloc`。
- **「放得下就走快路徑」只檢查主陣列**，下一筆配置就失敗。判斷式要包含這一步後續所有配置，含尾端 sort 的暫存。
- 走 managed memory 溢位前先 `cudaMemPoolTrimTo(pool, 0)`。只 prefetch GPU 那一半會多佔顯存，把後面的階段也擠進溢位；只 prefetch host 那一半沒有這個問題。
- 溢位後很慢不一定是 PCIe：曾是每個 thread 各自清零一塊結構，寫入無法合併，改成每個 thread 寫一個 `int4` 就快很多。

## 省顯存的改動

- 按典型用量配置，溢位時用實際數量重跑，比全部照上限配置省。重跑前重設領取游標，並測「溢出清單本身也很長」。先只計數再評估會多跑一次最貴的 kernel；改記住上次的密度加餘裕，並測「先跑密的小輸入、再跑大輸入」。
- 整筆搬移結構會讀到未初始化的尾端，initcheck 會報；應依有效長度搬移。

配置 API 的速度見 [pool 與配置速度](cuda-pool-allocation-speed.md)。

私人細節：用 `qmd.sh --private` 搜尋「GPU 顯存峰值 配置」。
