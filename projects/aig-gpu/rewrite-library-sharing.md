---
title: GPU rewrite 子圖庫的局部 gain 不等於整批共享收益
scope: projects/aig-gpu
status: active
updated: 2026-12-22
tags: [AIG, CUDA, rewrite, NPN, CULS]
---

替換 NPN 子圖庫後整鏈 AND 回歸時，先固定第一個分歧 pass 的輸入快照，再比較各根的預估 gain 與提交後的 AND。零增益替換可在批次實體化與 strash 時共用新結構，逐根預估 gain 不包含這筆收益。

## 局部 gain 與實際 AND 不一致

Ethernet 的固定第 5 步快照上，用 ABC 或 CULS 評估第 6 步時，CULS 局部候選的總 gain 較高，實際卻少消除約 7,300 AND。

## 找出是哪一類 NPN 造成回歸

在同一份快照上逐類換回原庫。代表真值 `0x035f`（class 91）單獨恢復 ethernet 約 7,350、netcard 約 3,000 個 AND。這類含相同 4 AND／3 層的不同 ABC／CULS 形狀。

- 對這種回歸，先交換單一 NPN 類別。不要用圖的大小或層寬猜測根因。

## 修正方向與失敗做法

- 保留原形狀、合併其他類別的候選庫，並交錯驗證所有圖。
- 失敗做法：直接依本地 AND 和深度做全庫支配剪枝。這樣曾讓三張大圖的層數回到約 88–99 層。
