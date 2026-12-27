---
title: "SRAM CLK 最小低脈寬卡住週期：成因、CTS 階段的修法與量法"
scope: domains/eda
status: active
updated: 2026-12-28
tags: [sram, min-pulse-width, duty, clock-tree, cts, innovus]
---

# SRAM CLK 最小低脈寬卡住週期

症狀：setup／hold 都過，post-sim 卻在 SRAM CLK 報 `$width`；或週期再縮幾十 ps 就不合法。macro 的 `min_pulse_width_low` 可能遠大於 `min_pulse_width_high`，50% duty 時週期下限是它的兩倍，比 `min_period` 更早卡住。

## 成因

- 失真主要來自最後一兩級。令每級 D = `cell_fall − cell_rise`，從 SRAM pin 往回數，低脈寬 = 半週期 − D1 + D2 − D3…。SRAM 的 CLK pin 電容大，直接驅動它的那級 D 最大，改主幹效果小。

## CTS 階段有效的做法

- clock tree 末端用 inverter，優先改末兩級（獨立 leaf、較大驅動、成對 inverter）。buffer-only tree 每級 D 同號、一路累加（Liberty 推算）。
- 更有力的做法是 CTS 前在每顆 macro 的 CLK 腳前串兩個反相 cell：第一顆推力強，第二顆上升慢、下降快（例如把 NOR 當反相器）。CLK 上升延後、下降不變，低電位就變長。一個設計的週期下限因此降低約 0.1 ns。
  - 第二顆越小，低電位越長，但 CLK 轉換變慢，clock-to-Q 會略增，要一起查 library。
  - 先確認流程規則允許。CTS 後手動加時鐘 cell 可能被禁止。
  - 這對 cell 至少延遲約 0.12 ns，不能拿來微調少數暫存器的時鐘；試過後不過的路徑從 33 條增加到 115 條。

## 無效或變差

- 收緊 leaf transition 目標：看似多出約 20 ps，但和重跑的變異一樣大，clock 延遲還多約 100 ps，輸出端餘量也變薄。
- 反相 SRAM clock：低脈寬仍是半週期，還多出半週期的 CLK→Q 路徑。

## 量測

- 每次建樹都要量。同一設定重跑，最短 low 會差 16–19 ps；換網表或重跑 CTS 後不能沿用舊結論。
- CTS 後就用時序報告估，和 SDF 模擬約差 1–4 ps，低於下限就停。最後以交付的 SDF 模擬為準。
- 在已完成的時鐘樹上插 cell 來估會偏樂觀（一次約 0.036 ns），因為重跑 CTS 會重長上游。候選用完整 CTS 比。
- 繞線後最佳化會改時鐘 cell 大小，低電位再縮。預留約 0.02 ns，每次最佳化後重查。
- 不同工具對「NOR 當反相器」的延遲曾差約 0.011 ns，逐顆 macro 用 STA 和 SDF 模擬比對。
- **不要只看脈寬有沒有過。** 末端換成上升慢的 NOR 型 cell 讓脈寬檢查變正，但有效邊緣晚了 259 ps，macro 輸出端 setup 與輸入端 hold 都轉負，等於要重調約 200 顆 flop。
- 只換 leaf 端接法時，rise 的位移方向可能和手算模型相反。排 skew 前用繞線後的 STA 取每顆 macro 的 rise／fall。

繞線後才發現不足，見 [sram low pulse clock eco](sram-low-pulse-clock-eco.md)。testbench 半週期取整見 [gate level sdf sim debug](gate-level-sdf-sim-debug.md)。

私人細節：用 `qmd.sh --private` 搜尋「sram clock low pulse cts duty」。
