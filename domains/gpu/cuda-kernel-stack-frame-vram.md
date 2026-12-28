---
title: CUDA kernel 的 stack frame 會佔常駐顯存
scope: domains/gpu
status: active
updated: 2026-12-29
tags: [CUDA, stack, local-memory, VRAM]
---

**症狀：** NVML 比 CUPTI 高出一大塊（曾見約 1 GiB 以上），且與輸入大小無關。

- 保留量至少是 stack 上限 × 可常駐執行緒數：RTX 4090 上 45056 B × 196608 ＝ 8.25 GiB；另一個程式實測約是這個乘積的 2.2 倍，不要只靠公式估。需要提高上限時，延到那個 kernel 前才設。
- **`too many resources requested for launch`，而且剩餘顯存較多時反而失敗**：驅動在設定上限後的下一次 launch 才拿 stack，某些 kernel 第一次 launch 還會再拿（曾見 130 MB）。若先依剩餘顯存配大緩衝區，launch 就沒空間。設好上限後，先用 0 筆工作 launch 該 kernel，再查剩餘顯存、決定緩衝區大小；被拒絕或剩太少就降低上限重試。驗證時讓另一個程序占住顯存，逐格測剩餘量，不要只用二分法。
- frame 大小用 `cuobjdump --dump-resource-usage <binary>` 查，不要從陣列大小推算（曾差約 9 倍）。
- 大陣列多半只用到少數格時，改成小的緊湊陣列加 bitmask，超過容量才走原本的函式。溢位那條路一般資料可能不會觸發，要另外測。
- 每執行緒放一張 64 個 64-bit word 的表，可能產生數十 KiB 的 frame，kernel 也很慢。把表分給同一 warp 的多個 lane，frame 和時間都會下降；投票要用一致的 subgroup mask，並跑 `synccheck`。
- 優先把最大的 frame 縮到其他 kernel 已使用的大小以下。
- 事後還原 `cudaLimitStackSize` 也能釋放，但有成本：`cudaDeviceSetLimit` 即使設成相同的值也曾要約 8 ms，下一次 launch 還會再長一次。
- 程式碼的堆疊縮短，不保證每個樣板實例的 frame 都變小；有的實例會增加。逐一用 `cuobjdump` 比對。
- 對時間線時，NVML 的上升可能比 CUPTI 的配置紀錄略早。用整個 `cudaMalloc` 主機呼叫區間對齊，再判斷是配置還是 stack。

其他峰值來源見 [顯存峰值與 pool](cuda-memory-peak-and-pools.md)。

私人細節：用 qmd.sh --private 搜尋「AIG kernel stack frame」
