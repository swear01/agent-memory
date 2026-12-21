---
title: AIG 反向層數、fanout 與 CSR 索引的計數規則
scope: projects/aig-gpu
status: active
created: 2026-12-21
updated: 2026-12-22
tags: [AIG, CUDA, reverse_levels, fanout, CSR]
---

`reverse_levels`、`count_and_uses` 或 `fanout_index` 在特定圖上耗時偏高時，先看引用集中度，不要只看圖的大小。

## 引用集中在少數節點
- 除了看圖大小，還要分開統計 PI 和 AND 的最高引用數，以及同一個 warp 有幾條邊指向同一節點。
- 6s299b685-comb 有一個輸入或常數被 701,028 條 AND 邊引用。
- 每個 warp 對同一目標先合併計數或最大值後，圖分析有明顯改善。twenty 和 twentythree 則近乎持平。
- `reverse_levels` 的 PI 和常數不需要喚醒上一層工作。只有這兩類能省去 pending 遞減。
- AND 仍需逐邊計數，並保留 release fence 與 acquire 讀取。

## resub 的 CSR 列超過 32 條 AND 邊
- resub 的 CSR 列若有超過 32 條 AND 邊，所有讀取點都要先檢查列長。
- 建表時只留長度和空間，不寫邊資料。
- 日後若改 fanout_limit、加入新的 CSR 消費者，或允許掃描長列的前綴，須同步檢查填表邏輯。
- 測試含 PO 的同一節點恰好有 32 與 33 條 AND 邊的情形，並覆蓋有無 ODC 的路徑。

## 延後追加回合的反向層數
- 延後追加回合的反向層數時，要分清兩份扇出數。
- 反向走訪的 pending 只算 AND 引用。否則 PO 沒有工作者，計數永遠減不完。
- 初始使用者索引要含 PO。原地修改後若沿用逐筆更新的扇出數重建索引，空洞計為零。已重導但尚未刪除的 AND 仍占兩個 fanin 槽，要等移除後才扣掉。
- 重編時可從總數扣除每條 PO，得到只算 AND 的引用數，用來初始化反向走訪。
- 用追加回合測試，直接對照重編圖每個節點的 AND 引用數，包含刪除全部 AND 的情形。
- 首批有提交但追加回合沒有編輯時，必須先補完反向層數，才能標記版本可重用。
- 深度修復前，用 `idle_followup_depth` 檢查下一次搜尋的候選數。
- 故意省掉反向走訪但仍發布分析時，最後的輸出深度可以正確，卻會把過深的替換送入選擇。
- 對重複引用同一節點的 PO，可用 65 個交錯正反相輸出，同時測兩個完整 warp、尾批與鏈結池用盡後的重建。
