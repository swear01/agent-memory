---
title: AIG GPU 走訪的停滯判定、block 粒度與 worker 數
scope: projects/aig-gpu
status: active
updated: 2026-12-22
tags: [AIG, CUDA, balance, traversal, profiling]
---

## 窄深圖分派與停滯判定

- **移除窄深圖分派後，hyp 或 div 的暖鏈變慢。** 原因是用單個 tile 的輪詢次數判定整批停滯，會在其他 tile 仍前進時就提早回到主機。輪詢時也要檢查裝置是否持續領取新 tile。暖鏈由約 0.43 秒變為 0.85–0.89 秒；加入此檢查後，6s299 回到約 0.45 秒，hyp 與 div 仍分別約 0.040、0.013 秒。
- 主機圖與主機分析的 revision 要分開，避免把只回讀的快照誤當成已分析。
- 以 `0755c08`／RTX 4090 移除窄深圖主機路徑時，512 個節點一組的裝置共用記憶體輪詢與順序掃描，完整 hyp 暖鏈分別約 679、605 ms，主線約 74 ms。加上順序掃描與裝置 ready queue 拓撲重排後，hyp 約 1.31 秒、div 約 0.92–1.08 秒。
- 把主機的順序掃描直接搬進 GPU block，仍受跨組相依與路徑序列限制。hyp 最長路徑只有 35% 節點為單 fanout，div 約 6%，只壓縮單 fanout 鏈不足以涵蓋兩圖。
- 追這條路時，先分開量層數分析、成環檢查與提交後重編號，並以每圖暖鏈確認品質。原始樣本與原型在 Athena 的 `~/Documents/archive/aig-archive/aig-round4/all-gpu/`。

## CUDA 走訪粒度

- **調整 block 或 grid 前，先核對 launch 的執行緒數與節點編號的步距。** 在 `410f5f4` 的實驗中，`rebuild_balance` 與 `rebuild` 的 block 縮到 64，但 `tile_traverse` 仍按 `kBlockSize`（128）計算 offset，漏掉半批節點，讓 `des_perf` 的短樹路徑等不到輸入。
- 調平行度可先固定 block 大小，只改 grid；或讓每個 warp 獨立取 32 個節點。比較時同時測長樹與短樹，並用 33、129 個 AND 的鏈檢查尾批。
- 用 Nsight 分開看單步與完整 `resyn2rs` 的四次 `rebuild_balance`。加倍 block 數在 netcard 的首次 balance 較快，但四次合計反而較慢。
- 按相依關係重建時，共用雜湊的可見配對會隨排程改變，需另外比較 AND 分布與 CEC。

## 常駐分析的 grid 與 worker

- **調整常駐分析的 grid 時，** 先跑 `test_gpu_deep` 的 `ripple_ladder`，確認 `analysis.ranked()` 仍會觸發。走訪只在還有未領取的 tile 時檢查停滯。
- 直接拉高 worker 上限，可能在第一次檢查前就領光窄深圖的工作，層數正確卻跳過排名。增派 worker 前要求每個 worker 至少分得兩個 tile，可保留這條回退路徑。
- 另用完整流程中重新編號的圖測正向與反向時間。原始輸入上最快的正向配置，在重編號後可能變慢。
- 證據：[走訪的停滯條件](https://github.com/swear01/AIG/blob/f665b96/src/gpu/tiles.cuh#L84-L100) · [深圖測試](https://github.com/swear01/AIG/blob/f665b96/tests/gpu/test_gpu_deep.cpp#L544-L548)
