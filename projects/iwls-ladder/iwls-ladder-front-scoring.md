---
title: IWLS ladder 前緣與計分驗證
scope: projects/iwls-ladder
status: active
updated: 2026-12-22
tags: [IWLS, scoring, pareto, score_joined, ABC]
---

## 固定分與模擬排名

IWLS 2026 比較排名時，分開報告固定 VBS 封頂分數與加入我方後的模擬排名。
- 固定數列用 `scripts/score_ladder.py` 做輪次比較。
- 排名用 `scripts/score_joined.py`：對 12 隊已獲官方認可的 10,537 份 AIG 實際跑 ABC print_stats，核對 scores.csv 全部 1,200 格及 12 個總平均後，才把我方快照加入聯集，再重建 VBS 重算所有隊伍。
- 直接讀 AIGER header 的面積在 ex211、ex216、ex253 各有一個前緣值比 ABC 多 1，會改變深度集合，不能用 header 面積代替 ABC 讀數。
- 固定分數不能直接插進官方榜。公開隊伍的電路只用於評分。

## 完整 Pareto 前緣

- IWLS 保留通過真值表驗證、符合命名層數範圍的完整 Pareto 前緣。
- 若新電路比該題最深的凍結目標更深但面積更小，固定深度分數不變，但加入第 13 隊重算時可能新增共同深度。
- 用上輪前緣加本輪未超過原上限的新點做對照，不要連同既有深點一起刪掉。
- 追蹤優勢題時，先從上輪 joined.tsv 固定領先題目，再分開計算固定深度、完整前緣與對手分差。
- 參見[第九輪驗證](https://github.com/swear01/iwls-contest/tree/main/ladder/seed9)。

## 前綴與不同資料路徑

- 做多架構 seed 篩選時，即使被舊前緣支配，也要保留每種不同資料路徑的代表，才能做 GPU 深度掃描（細節見 [GPU 階段排錯](gpu-stage-aig-bin.md)）。
- 同一架構只調 K、精度或移位順序歸在同一組。
- 第十三輪的乘法 ex264 L18 特別有效，見 [第十三輪](https://github.com/swear01/iwls-contest/tree/main/gen/seed13)。舊盲測目錄已移除，重驗見 [合成方法與 Wiki](iwls-ladder-methods-and-wiki.md)。
