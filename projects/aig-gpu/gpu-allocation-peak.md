---
title: AIG 暖跑配置峰值要追蹤工作區成長的瞬間
scope: projects/aig-gpu
status: active
updated: 2026-12-17
tags: [AIG, CUDA, VRAM, Nsight]
---

量 GPU 實際配置峰值時，在同一個 CLI 程序重讀輸入再跑一次完整流程。用 Nsight Systems 的 CUDA memory usage trace，逐程序、裝置按時間累加 `CUDA_GPU_MEMORY_USAGE_EVENTS` 的 Device 配置與釋放。NVML 程序採樣另報，包含 CUDA runtime 持有的顯存，也可能漏掉短尖峰。使用自建 pool 時另看 `UsedMemHigh` 和 `ReservedMemHigh`，不要把各 pool 的高水位當成同時發生。

AIG #66 的冷跑峰值在 `refactor -z`，暖跑可在第一次 `rewrite` 建 cut 表時更高。圖的 AND 數即使只波動少量，`WordBuffer::reserve` 先配新區再釋放舊區，兩張全圖 cut 表可同時活約 40 微秒。單看 pass 結束時的保留容量會漏掉這段，毫秒級 NVML 採樣也可能錯過。另一個暖樣本的尖峰出在 claims 成長。降低配置峰值時先拿冷暖事件對照緩衝區生命週期，已失效的工作區可以在排好最後的讀取後先釋放或重用。 [AIG #66](https://github.com/swear01/AIG/pull/66) · [Nsight Systems](https://docs.nvidia.com/nsight-systems/UserGuide/index.html)

即使已在同一個 stream 先排 `cudaFreeAsync`，再排較大的配置，pool 仍可能同時保留新舊兩份 backing pages。Valkyrie 的 `twenty` 在 `refactor -z` 候選區微幅成長時，pool 的保留量約是同時使用量的兩倍，持續約半秒。NVML 程序峰值高而 CUDA 存活配置低時，對照同一時點的 pool `ReservedMemCurrent` 和 `UsedMemCurrent`。對內容已失效的 scratch，只在容量成長時排入舊區釋放並同步，再請求新區。CUDA 預設 release threshold 為零，這個順序在該圖的同機冷暖重跑降低了程序峰值。評估修正時仍要重測整鏈時間。 [AIG #67](https://github.com/swear01/AIG/pull/67) · [CUDA pool 頁面回收](https://docs.nvidia.com/cuda/cuda-programming-guide/04-special-topics/stream-ordered-memory-allocation.html#physical-page-caching-behavior)

NVML 比 CUPTI 高出約 1.45 GiB、且與圖大小無關時，先查 kernel 的 local memory。CUPTI 與自己包的配置紀錄都看不到 runtime 為 stack frame 常駐的區塊。AIG `evaluate_refactor_roots` 每執行緒 frame 約 8.7 KiB。#73 依 cut 葉數縮小暫存陣列，大圖 refactor 結束後同步，再把 `cudaLimitStackSize` 設回進入時的值，twenty 的 NVML 從 7710 降到 6426 MiB，暖跑不變。`cuobjdump --dump-resource-usage` 可列出各 kernel 的 frame。暫時的大圖暫存不要改用預設池的 `cudaMallocAsync`：#71 在 twenty 上試過，整鏈從約 10 秒變成一百多秒，程序 RSS 約 14 GiB；改回 `cudaMalloc`／`cudaFree` 後恢復。改配置 API 時都要重量大圖整鏈時間。 [AIG #71](https://github.com/swear01/AIG/pull/71) · [AIG #73](https://github.com/swear01/AIG/pull/73)

GPU rewrite 的 compact claim 要把 own/prot 容量和候選資格分開。無條件把每筆 claim 從 6 own／14 prot 擴到完整上限，twenty 與 twentythree 的 NVML 峰值各多約 1.7 與 1.9 GiB。先照原容量寫入，若這一批有 claim 放不下，從原 match 重建完整候選再做相同的衝突選擇。這樣典型批次仍只配置 compact claim。把 prot 容量降到 2 並讓 b19 進 compact 路徑，可重現溢位，重評後的輸出通過 ABC 位置式 CEC。量測這種變更時要將額外的裝置讀回也計入暖鏈。 [AIG PR #89](https://github.com/swear01/AIG/pull/89)

在 `0abcda0` 的 6s299b685-comb，常駐非 sparse refactor 成長 `CandidateEvaluator::results_` 時會讓兩份候選表並存。把 refactor 與 resub 的候選工作區統一改為 `reserve_released`，12 輪交錯的 RTX 4090 峰值從 5470–6686 MiB 收斂到 5470–5472 MiB。故障注入可攔截特定大小的 `cudaMalloc`，先回傳 OOM 再讓重試失敗，並比對兩次 `write` 的已發布 AIG 是否逐位元相同。已發布圖的儲存和候選工作區分開，只有工作區可先退休。

三張 MtM 圖的 `rewrite -z` match 實數約為 AND 的 59–66%，正增益首輪約 2%。即使較早的 pass 已把實體 match 表擴大，`0abcda0` 仍會在每次評估把邏輯容量重設為 AND/4，因而重跑整個 kernel。診斷時一起記錄實數、傳入 kernel 的容量和已配置 bytes。修正沿用已配置的 slots，零增益從 2/3 起配，保留溢位時的實數重評。一般 match 把 gain 與 cut slot 存在同一個 word，可從 20 減到 16 bytes，帶特殊標記的 factoring match 則用固定 gain。重測時看 NVML 樣本上緣和中位數。量測與故障腳本在 `~/Documents/archive/aig-archive/aig-round4/speed-mem/`。

想把「大圖才釋放」的緩衝規則改成每張圖都適用時，先逐項分開量。把每個大小判斷換成環境變數可調的門檻，一個執行檔就能逐項測兩個方向（全走大圖路徑、全走小圖路徑），再測組合。AIG #102 在 RTX 4090 的結果：共用候選區做提交暫存、cut 表先放再配、rewrite 的 compact claim 與不保留 ALAP 緩衝可以全圖適用，中圖峰值少 118–694 MiB、每個 rewrite 步驟多 1.3–3.4 ms；每次提交後放掉候選與勝者緩衝則讓 0.5M–4M AND 的圖慢 7–17%，不放又讓 15M AND 的圖多 0.5–0.8 GiB，兩個方向都要付代價。`cudaDeviceSetLimit(cudaLimitStackSize)` 即使設回相同的值也要約 8 ms，下一次 launch 還會再長一次；與其事後還原上限，不如把最大的 kernel frame 縮到其他 kernel 已保留的大小以下（`cuobjdump --dump-resource-usage` 列 frame）。放掉 270 MiB 的 refactor 工作區後，下一個 rewrite 步驟會慢 1–5 ms，單看 refactor 步驟會低估成本。netcard、leon3_opt 的 balance 步驟本身在 20–45 ms 間跳動，整鏈中位數要 12 對以上才分得出 3% 的差異，判斷時看逐步時間。 [AIG #102](https://github.com/swear01/AIG/pull/102)

改掉大小門檻後，原本只有大圖會走的路徑會遇到退化輸入。#102 把 balance 的預取上傳改成全圖適用時，沒有 AND 的圖因為沒有 parent 可連結，裝置陣列從未寫入，輸出被寫成常數 0；零 AND 的圖要走一般上傳。這類變更要補零 AND 與極小圖的測試。

更改共用 ISOP 時，分別量 `refactor` 和 `dcrefactor` 的編譯資源與 NVML。演算法堆疊縮短不保證兩種 CUDA 實例的 thread frame 都縮小。用 `cuobjdump --dump-resource-usage` 比對相同變數數、候選容量與稀疏模式的 `evaluate_refactor_roots`。在 RTX 4090、CUDA 13.5 上，[兩變數直接解](https://github.com/swear01/AIG/commit/3af0de67a6d04b966d29a6033f998b16f86bac94) 讓一般實例的 frame 減 128 B、含 don't-care 的實例增加 112 B，兩條路的 cudaMalloc 工作區都不變。確認熱點改動生效時也要檢查 Ninja 是否真的重編了 `refactor.cu`，它經由 `window.hpp` 間接引用 `factor.hpp`。

改動 refactor 候選緩衝區或 warp 派工時，讓溢出清單本身也超過常駐執行緒上限，才能檢查重跑前是否重設領取游標。正增益首輪預留四分之一時，262,149 組獨立的 `(a & b) | (a & !b)` 會留下 65,537 個待重跑根，足以在 128 個 SM、每 SM 三個 128-thread block 上跑多批並覆蓋尾批。若 memcheck 和 synccheck 通過，仍要用 initcheck 查裝置間複製。原版整筆搬移候選時曾讀取 AND、own、prot 陣列未初始化的尾端。依各欄位的有效數量搬移後，三項檢查都通過。[修正與重現測例](https://github.com/swear01/AIG/commit/766e2df789aba2a8464f00e75d80fe4e1f98946c)
