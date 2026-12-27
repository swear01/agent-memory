---
title: Polar code 位元通道的可靠度比較：加號多不一定贏
scope: domains/coding-theory
status: active
updated: 2026-12-28
tags: [polar code, partial order, Bhattacharyya, BEC, BMS, 5G]
---

慣例：左邊的符號先做，`+` = 1（BEC 上 Z → Z²），`-` = 0（Z → 2Z − Z²）。

## 比較順序

1. 逐位支配：對方有 `+` 的位置你都有，你一定不差。
2. 把相鄰的 `-+` 換成 `+-`（`+` 往前移），一定不變差。
3. 前兩條推不出來時沒有通則，要用 density evolution 或 Gaussian approximation 算。長碼的順序可能隨 SNR 改變。

## `-++`（011）對 `+--`（100）

- 前兩條規則推不出這一對，但 `-++` 比較可靠。BEC(0.5) 的 Z 是 0.316 對 0.684；5G 序列在 N=8 是 `[0,1,2,4,3,5,6,7]`，3 排在 4 後面。
- 已有證明，但只到 Bhattacharyya 參數：[New Partial Orders of Polar Codes for BMSC](https://arxiv.org/html/2404.06736) 的 Example 2(a) 說，對任何 BMS 通道 Z(W^011) ≤ Z(W^100)。這不是 degradation，也不保證錯誤率較小；後兩種意義下沒有找到結論。

## 「`+` 較多就贏」的反例

N=32、BEC(0.5)：`--+++`（index 7，三個 `+`）的 Z 約 0.597，`++---`（index 24，兩個 `+`）約 0.403。`+` 少的反而可靠。

寫 index 時先核對位元串：`---++` 是 3，不是 7。
