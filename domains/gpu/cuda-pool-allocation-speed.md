---
title: cudaMallocAsync 在 ulimit -v 下顯存沒滿卻 OOM 或默默變慢，以及常駐程序的 pool 歸還
scope: domains/gpu
status: active
updated: 2026-12-28
tags: [CUDA, cudaMallocAsync, memory-pool, performance]
---

## 顯存還有空間卻 OOM：`ulimit -v`

共用主機常用 `ulimit -v` 限制每個程序的虛擬位址，而預設 pool 會預留大量虛擬位址。

- **症狀：** 顯存充足時 `cudaMallocAsync` 回 OOM，接著主機端配置或建立執行緒也失敗。另一種表現只變慢不報錯：建 pool 失敗後默默退回 `cudaMalloc`，每次配置都成了 driver 呼叫。建 pool 失敗時要印警告。
- **先看** `ulimit -Sv`、`ulimit -Hv` 與 `cudaMemGetInfo`。
- **解法：** `cudaMemPoolCreate` 時設 `cudaMemPoolProps::maxSize`，再用 `cudaMallocFromPoolAsync`；並保留一條不走 pool 的路徑，處理大於 pool 的請求。
- RTX 4090、上限 60,000,000 KiB 的對照：先用 `cudaMalloc` 取 6 GiB，再向預設 pool 要 96 MiB，OOM；改用 `maxSize` 8 GiB 的 pool 就成功，但 `VmSize` 增加約 16 GiB，所以 pool 上限也要算進位址空間。

## Release threshold

- **症狀：** 改用預設 pool 後 kernel 時間不變，流程卻變慢，或每步配置要 18–40 ms。threshold 預設 0，每次同步都把閒置顯存還給驅動。
- 提高 `cudaMemPoolAttrReleaseThreshold` 後，八個案例大小輸入都變快，峰值只變動 −3% 到 +6%。多張 GPU 時每張的 pool 都要設。
- 常駐程序在等下一個指令時用 `cudaMemPoolTrimTo` 歸還，否則閒置也占著全部工作區。判斷閒置前先看輸入緩衝區裡還有沒有已讀進的指令；每行之間都 trim 會抵銷加速。讀檔失敗時也要歸還。
- 這種常駐程序逐條送指令量到的時間偏慢，計時要用一次送完的腳本。
