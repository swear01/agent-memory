---
title: Valkyrie 的 CUDA pool OOM 可由程序位址空間上限引起
scope: machines/valkyrie
status: verified
updated: 2026-12-22
---

Valkyrie 的 SSH 工作程序若在 CUDA 還有顯存時收到 `cudaMallocAsync` OOM，先看 `ulimit -Sv`、`ulimit -Hv` 和 `cudaMemGetInfo`。2026-12-05 的 SSH 軟硬位址上限同為 60,000,000 KiB。預設 CUDA pool 會預留虛擬位址，程序可能先碰到這項上限，接著又在主機端配置或建立執行緒時失敗。

## 有界池的解法

- 在另一台 RTX 4090 套用同一位址上限後，先以 `cudaMalloc` 申請 6 GiB，預設池再申請 96 MiB 回傳 OOM。
- 改用 `cudaMemPoolCreate` 設定 `cudaMemPoolProps::maxSize` 為 8 GiB，再以 `cudaMallocFromPoolAsync` 請求相同 96 MiB，成功。
- 建立有界池時 `VmSize` 增加約 16 GiB。池的上限要一起納入程序可用的位址空間，並保留大於池預算時的一般配置路徑。
- Valkyrie 保持原上限。

參考：[CUDA stream-ordered allocator](https://docs.nvidia.com/cuda/cuda-runtime-api/cuda_runtime_api/group__CUDART__MEMORY__POOLS.html)
