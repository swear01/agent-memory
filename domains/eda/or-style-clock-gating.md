---
title: "OR 型 clock gate 取代 latch 型 ICG：省電、X 卡死與時序條件"
scope: domains/eda
status: active
updated: 2026-12-28
tags: [clock-gating, icg, or-gate, design-compiler, primetime, low-power, x-propagation]
---

# OR 型 clock gate 取代 latch 型 ICG

在一個以小 clock gate 為主的設計上，把 latch 型 ICG 換成 OR 型（`gclk = clk | ~en`）後，「能量×面積」改善約 6%，再縮小這些閘又省約 3%。

## 時序條件

- enable 只有半個週期（clock 為高時才能變），太深的路徑留 latch 型，週期下限也會被它卡住。
- 先把 enable 變早，才有更多閘能換。例如把 mode 訊號在 reset 時存進 flop，讓 enable 不必等晚到的搜尋結果。
- 之後的 netlist ECO 只要動到 enable 的扇入錐，就可能把最早到達時間拉到上升沿之前而出毛刺，功能等價檢查抓不到。把錐內的改動剔除，或逐個 gate 檢查 min／max arrival。

## 做法

- 手寫的 root gate 直接寫成 OR。工具自動插的先照原樣合成，再用 Tcl 逐顆看 enable 到達時間，來得及的才換。
- DC 自己的 OR 型 gating 選項實測面積反而大增，不如合成後替換。
- 扇出上百的寬 gate 很少打開，不換也不縮；縮小後 hold 和功能都失敗。

## Gate sim 卡死

- 症狀：某些模式的 gate sim 從頭到尾沒有輸出，RTL 正常。
- 原因：OR root 閒置時輸出是高。掛在它下面的 latch 型 ICG 只在 clock 低時鎖 enable，從開機起一直是 X。
- 修法：OR gate 的 enable 加上 `| rst`，讓 reset 期間有 clock。後來為省面積拿掉 `| rst`，同樣的模式又全部失敗，而省下的面積不到 0.13%。

相關：[clock gating fanout and hold](clock-gating-fanout-and-hold.md)、[post synthesis netlist eco energy](post-synthesis-netlist-eco-energy.md)
