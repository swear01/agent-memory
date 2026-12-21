---
title: "輸送帶 fixpoint 需遵守每 tick 的移動上限"
scope: projects/games
status: active
updated: 2026-12-22
---

# 輸送帶 fixpoint 需遵守每 tick 的移動上限

帶一個空位的環狀輸送帶可能使 `while(movedThisPass)` 持續成立，同一單位可跨多輪在同一 tick 內反覆移動。

- 依遊戲契約限制每個單位每 tick 的移動次數（`movedThisTick` guard），讓迴圈有有限的進展界線。
- 檢查新增單位是在 MOVE 前後的哪個位置加入，避免追蹤陣列不一致。
- 此修法未驗證。暫無輸出本身不能當成無限迴圈的證據。
