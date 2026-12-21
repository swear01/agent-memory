---
title: AIG GPU cut 列舉與 refactor/resub 的 warp 活躍 lane 效能
scope: projects/aig-gpu
status: active
created: 2026-12-21
updated: 2026-12-22
tags: [AIG, CUDA, Nsight, warp, cut, refactor, resub]
---

看 Nsight 的 warp 或 lane 利用率時，先分清同名 kernel 的不同啟動，再決定怎麼改。

## 同名 kernel 的不同啟動要分開看
- `evaluate_resub_roots` 要分別看單執行緒初篩和多 lane 精確驗證。同名不同啟動的活躍 lane 數可能相差一倍以上。
- rewrite 的裝置追加回合要看 occupancy。擴大 grid 後，每條 warp 指令的活躍 lane 沒變，但每個 SM 能同時執行更多 warp。
- 用 Nsight Systems 加總整個流程各次啟動的時間，排序成本另外列出。

## `evaluate_refactor_roots` 的 Avg. Active Threads Per Warp 偏低
- 先分開測圖的規模，和同一個 warp 的根是否相似。
- 用互不共用 PI 的同一電路副本做實驗。依副本串接 AND 編號，或依原節點交錯排列 32 份副本。兩種排列都要保持拓撲順序。
- 反解每個 fanin 和 PO，驗證結構一致。
- 以 b17 與 b19 測試時，串接 32 份會提高 occupancy，但每條 warp 指令的平均活躍 lane 幾乎不變。交錯後接近 30。
- 交錯也會改變記憶體區域性，所以不能把合成對照的加速比套到一般電路。
- 用 Nsight Systems 另量首個搜尋 kernel，避開提交順序改變後的追加回合。
- 驗證真實派工時，要計入分組成本、完整流程和輸出品質。

## 真實圖的 refactor 分組
- 量真實圖的 refactor 分組時，先把流程進到 refactor 前的 AIG 存一份，兩版都讀回同一份。各自重跑前幾步可能得到不同的圖。
- 用 Nsight Compute 比較第一次搜尋的活躍 lane 和 thread 指令數。用 Nsight Systems 分別加總排序、第一次搜尋與其餘搜尋。
- 短清單把根分散到更多 warp 時，活躍 lane 可能降低，但整批更快。
- 若要修改區塊排序的位元範圍，保留至少一位能區分尾組填充值與最大合法鍵的高位。測試不滿一組且結構鍵全為一的輸入，檢查輸出剛好是原根清單的一個排列。

## GPU resub 的 WarpStore 索引
- GPU resub 的 WarpStore 讓多個邏輯 lane 共用一組真值表資料列。
- 若把短清單分給不同實體 warp，表寬可能同時為 1、2 或 4 個 word。
- 索引要讓邏輯 lane 成為最內層，使它對 32 取餘數永遠等於 lane。
- 若先加 lane 再乘當前表寬，多個 warp 可能同時寫到同一地址。這種衝突仍在配置範圍內，memcheck、synccheck 和 initcheck 都能通過。
- 改派工或工作區時，要跑 mixed_table_widths 測試（位於 tests/gpu/test_gpu_resub.cpp）和實際流程的 ABC 等價檢查。b17 單步 resub -K 8 -N 2 能快速暴露這個問題。

## 四葉 cut 的 GPU 列舉
- 合法葉子是正 ID，空位補零。固定索引的合併與子集合檢查利用這個約定。
- 每次挑兩列中最小的葉子，相等時同時往前移。
- 保留槽位互不支配，所以已知候選被支配時可直接放棄。
- 否則從最低的刪除位元開始，用最後一格覆蓋，連它的刪除位元也一起移。
- 用 cuobjdump 比較暫存器與 stack。用 Nsight Systems 加總同一條指令內所有 enumerate_wide。
- 分支一致率可能下降，但 warp 指令與分歧分支的總次數同時大減。
- 用固定圖依節點與槽位順序串接 begin、所有葉子、truth、size、value，比對各個建置的 SHA-256，排除結構 padding。
- 做完整表回讀時，count 以外的槽位並未寫過。initcheck 會檢出整段複製未初始化的空位。

## 寬圖 cut 的每根合併
- 寬圖 cut kernel 的時間也可能花在每個根內部的 cut 合併。
- 層的 AND 數至少 1,024 時，改為每個 warp 處理一個根，平行合併 fanin cut 對，再由單 lane 做支配過濾。
- multiplier ×16 的暖跑 cut 從 41.6 ms 降到 17.1 ms，每輪仍是 143 次 cut launch。

## enumerate_wide 的插樁結果
- AIG 5d3e40c 的 `enumerate_wide<16>` 每 257 個 block 取第一個 warp，用 `clock64()` 拆階段週期。
- 以軟體計數判斷各 lane 是否真的合併，或比對 subset。
- twenty 最慢四層的樣本中，合併約佔 44%，平行 subset 檢查約 19%，lane 0 重播約 6%。
- 支配幾乎沒有刪掉候選，signature 已擋掉 77%。所以優先按實際配對形狀看合併熱點。
- 細節見 `~/Documents/archive/aig-archive/aig-round4/enum-ncu/REPORT.md`（athena）。
