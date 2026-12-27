---
title: "RTL 模擬全對，合成卻跑不完、面積爆掉或差幾十 ns：寫法造成的膨脹"
scope: domains/eda
status: active
updated: 2026-12-28
tags: [design-compiler, systemverilog, rtl, divider, dynamic-index, area, critical-path]
---

# RTL 模擬全對，合成卻跑不完、面積爆掉或差幾十 ns

數字來自一個 0.13 µm、目標週期約 1.8 ns 的加速器。

## 症狀

- DC 跑了 2.5 小時還沒開始最佳化，log 一直逐顆重建同類子模組（約 8 秒一顆，超過 1,100 次）；首次 mapping 的面積是可用面積的 26.6 倍。
- 單拍路徑 29.9 ns（111 級 cell）。
- RTL 模擬不看時序與面積，所以前面都沒發現。看起來像合成參數或佈局問題，但改 effort、換機器、把模組縮到 1/16 都沒有用。

## 三種寫法

- **用 `int` 做 `/`、`%`。** `int` 是 32 位元有號數。位址函式寫成 `x / 24`、`x % 24`，被 generate 或迴圈展開數百次，就得到上千個 32 位元有號除法器。除數是常數也一樣，合成器不會自己收窄被除數。
  - 先截到真正的無號位寬，再拆解（例如 x/24 = x[8:3]/3，餘數用乘回相減），對所有輸入窮舉驗證。單一位址的商與餘 34,831 → 4,383 µm²，該段合成時間 132 → 24 秒。
  - 只收窄還不夠：乘上三百多份展開仍超過 1M µm²。連續位址可共用一個基底，其餘用遞推（加一、到 24 歸零並進位）；未驗證。
- **任意位置的動態讀寫。** 幾十個上百選 1 的讀取，加上用 `int` 當 index 的 scatter 寫入，會攤成上百萬個 leaf cell。索引實際上有對齊或範圍限制時，改成 word 對齊讀取、小窗口加短移位、每 entry 寫入致能：一個模組由 1.58M 降到約 0.42M µm²，拍數不變。範圍假設要從上游 RTL 證明或加常駐 assertion，不能只看測試樣本。
- **以 `int` 累加的 popcount／rank 逐位串接**，一拍內變成幾十級。改成 log 深度仍不夠時切 pipeline，先算好多出的拍數。

## 判斷是不是 RTL 的問題

看最差路徑的 cell 延遲與連線延遲比例。曾有一條 126 級的路徑：cell 40.59 ns、連線 0.156 ns。這種加列、換 floorplan 都救不了，只能改 RTL。

## 改法容易誤判的地方

- 想用 clock gating 拿掉 hold mux 省面積時，先看現有網表的 gating 比例。`compile_ultra -gate_clock` 可能已蓋住 99% 以上的暫存器。
- 改回授迴圈時比**整圈總延遲**。一次修改讓三族最慢路徑各快 261–542 ps，重新映射後整圈反而多 750 ps。可先用 Yosys + OpenSTA 比同一組邊。

相關：[accelerator idea screening](accelerator-idea-screening.md)、[dc evaluating small area changes](dc-evaluating-small-area-changes.md)
