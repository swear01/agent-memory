---
title: AIG 常駐提交與深圖 rebuild 的 GPU 時間
scope: projects/aig-gpu
status: active
created: 2026-12-21
updated: 2026-12-22
tags: [AIG, CUDA, commit, rebuild, Nsight]
---

常駐提交只有深圖變慢時，先看裝置時間，並分開量 cut 和提交的依賴重建。

## 依賴重建的串行解依賴
- sqrt ×8 的頂向 cut 約 0.6 ms，但兩次提交的串行解依賴各逾 500 ms。
- 將尚未解析的節點依連通分量分組後，暖跑單輪由約 1,109 ms 降到約 199 ms。
- 尚未重接的 DAG 用 fanin 計數排就緒節點。佇列排空後，仍受成環阻塞的部分才走分組 DFS。

## 深圖提交的 Nsight 核心項目
- 深圖提交的 Nsight 核心項目是 `rebuild`、`finish_ready` 與 `assign_budget`。
- 若活節點標記成為瓶頸，可保護所有 PO，從零 fanout 的節點剝除死 cone，省掉沿深圖活路徑的反向同步。
- 比較深度重試數時，舊的 `depth_fallback` 只代表該輪曾經重試。
- 提交的 `initialize` 次數扣掉改寫輪數，才是額外重建數。再扣掉 `filter_depth` 次數，剩下的才是最後整批回退。
- 比較 multiplier×16 的 `-z` 耗時時，同時記輪數，並交錯量固定輪數。收斂輪數的變異會蓋過每輪成本。

## 窄圖提交仍隨深度增加
- 窄圖的提交時間若仍隨深度增加，即使就緒佇列已省掉重試掃描，也要看每個 AND 是否仍要等前一節點完成配置與 strash。
- 做法是將非規範批次實體化、固定點 strash 與精確拓撲分開，並重用排序後的 host 快照做下一輪分析。
- 量測時看每輪提交、收斂輪數及五圖 AND 品質。

## rewrite -z 後段突然變慢
- 中型圖若只有後段的 `rewrite -z` 突然變慢，先用逐 pass 暖跑與 Nsight 核對 `finish_unresolved`。
- Valkyrie 的 mem_ctrl 在相同 D 下，第二次 `rewrite -z` 的時間主要耗在兩次分組 DFS。
- 擴大就緒佇列的適用範圍後，受回接循環阻塞的分量仍會留給 DFS。
- 沿用平行 strash 與主機線性拓撲後，整鏈交錯複測由 101 ms 降到 46 ms，且通過 CEC、深度與 canon。
- 比較品質時，保存每個時間樣本對應的 AND，並並列多個樣本的 AND 範圍。

## rebuild_balance 的 grid
- 調整 rebuild_balance 的 grid 時，要同時比較單步與完整流程。
- vga_lcd 和 b19 都少於 262,144 個 AND，前者淺，後者深。
- 擴到 512 個 block 時，兩張圖單步都加速，但 vga_lcd 完整 resyn2rs 裡後段重建變慢；b19 仍受益。
- 用固定輸入交錯測 128、256、512 個 block，並另外對照每次流程中重建時間的總和。
