---
title: Yosys abstract 要接 -enable，而且不會真的減少 state
scope: tools/yosys
status: active
updated: 2026-12-28
tags: [yosys, abstract, cutpoint, btor2, ric3, formal]
---

Yosys 0.69 實測：

- **無條件的 `abstract -value`／`abstract -state` 會留下衝突的 driver 和 logic loop。** 加一條恆為 1 的 wire，用 `-enable` 接上。`abstract -init` 沒有這個問題。
- **`abstract` 保留原本的 flip-flop 和 next-state 邏輯**，所以 state 數不變。要讓模型真的變小，刪掉驅動該訊號的 register，再跑 `setundef -anyseq` 和 `opt_clean`（兩個設計分別由 20 變 6、39 變 24）。做完比對 state 數。這是放寬：SAFE 可套回原模型，反例要回原設計 replay。
- 從 flat netlist 收集訊號名時，濾掉展開迴圈留下的 `name[4:0]` 暫存線，否則會撞名。

模型變小不代表求解變快，見 [case split 與抽象](../../domains/verification/case-split-vs-abstraction-for-ic3.md)。`write_btor` 的另一個問題見 [zero-width uext](write-btor-zero-width-uext.md)。
