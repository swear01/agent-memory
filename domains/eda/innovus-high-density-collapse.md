---
title: "Innovus 高密度設計崩潰：先算放不放得下、density 被最佳化撐爆、CTS 過關但繞線後崩掉"
scope: domains/eda
tool: innovus
status: active
updated: 2026-12-28
tags: [innovus, density, optDesign, CTS, IMPSP-2021, IMPSP-190, IMPOPT-310, PODV2, buffer tree]
---

# Innovus 高密度設計的崩潰

環境：Innovus 25.10、130 nm、多顆 SRAM、數萬個 std cell。

## 送 APR 前先算

- 先算 `(cell 面積 − macro 的 Liberty 面積) / 可用 row 面積`。DC 在更短週期 0 violation，不代表網表進得了同一個外框。算出來超過 100% 的網表，靠 pre-CTS 面積回收硬縮後仍沒有一次收斂，因為回收把 DC 放大的 driver 又縮回去。
- `IMPSP-190`（utilization 超過 100%）但別的 netlist 放得下：剛合成的網表比經過一次擺放與 resize 後匯出的大。先在較大的 die 跑 pass-1、匯出，再放進小 die。不同 netlist 的 floorplan 結論不能互套。
- preCTS 後約 96% 以上就停，縮網表或放大 die。`maxDensity` 擋不住。
- 縮小 die 不會逼工具縮 cell。過密後它忙著放大 cell 和插 buffer，面積反而增加。略為加大 die 也可能被 opt 吃掉，要重看各階段密度。
- `setupTargetSlack` 設太高（0.20）會讓面積膨脹，改 0 後 CTS 後密度約降 6 個百分點。前段禁止 flop 縮小也一樣：面積回收太早停，後面直接超過 100%。密度已高時，加大 setup uncertainty 換餘裕也只會讓 setup 與 DRC 變差。

## post-CTS 的 DRV 修正可能毀掉 setup

- 症狀：`optDesign -postCTS -drv` 後 WNS 掉約 0.5 ns，RC 與 clock 都沒變。原因是關鍵資料路徑被插入最小驅動的 buffer，refinePlace 又搬動上萬顆 cell。
- 有效：`setOptMode -addInst false`，只准改尺寸；或禁用最弱的 buffer／inverter。只禁用 clock buffer 幾乎沒用，它會改插同樣弱的一般 buffer。
- 另一個 DB 上同一步反而改善 0.9 ns，所以先在 CTS checkpoint 做 A/B。

## macro 供電環帶上的 std cell

- SRAM LEF 是 `CLASS RING` 且環帶內沒有低層金屬 OBS 時，macro bbox 內會建 row，cell 合法擺進去卻很難接出。
- 查法：列出 route 長度超過 early global route 估計 3 倍的 net，看多出的線段落在哪裡。eGR overflow 報告看不出來。
- die 已很滿時，擋整個 bbox、擋接縫、限制環帶密度、封低層金屬都失敗，上千顆 cell 無法合法擺放。先要有空位。刻意利用環帶也不划算，見 [innovus macro channel density limit](innovus-macro-channel-density-limit.md)。

## 超過 95% 時最佳化不動

密度超過 max density（預設 95%）時，`optDesign` 直接跳過（`IMPOPT-310`），setup 和 hold 都不變。先看 log，再判斷「優化無效」。

# 各階段怎麼長，以及 CTS 過關後崩掉

Innovus 25.1，約 5–6 萬顆 cell、時脈很緊的 design，數十次 run 的觀察。

## Density 是最佳化長出來的

- 症狀：place 後 90–94% 看似放得下，之後 detail placement 停住、上千顆 cell 找不到位置（`IMPSP-2021`），post-route 冒出 −1 到 −7 ns。
- 增加量：preCTS `optDesign` 約 +3 到 +9 個百分點，CTS 期間的 opt 再 +3 到 +9。
- `setOptMode -maxDensity` 讀回已設定，仍衝到 100–105%；更低的 cap（0.93／0.95）也沒守住，還讓 CTS 後的 WNS 大幅變差。不要靠 cap。
- 每階段後自己算 density，超過就停。最後接近收斂的 run 走的是加大 die：place 0.824、preCTS 0.853、CTS 後 0.896。CTS 後量到 0.97 以上的 run 沒有一個收斂。

## 跳過最佳化也不行

- `place_design -noPrePlaceOpt` 連「刪除 buffer tree」也一起跳過，checkPlace 數萬個違規。先跑 `deleteBufferTree` 後 placement 合法，但高扇出 net 沒有重建 buffer，只跑 CTS 的時序差數 ns 到數十 ns。
- 跳過 `optDesign -preCTS` 後，`clock_opt_design` 會以「current DB is not PODV2 DB」拒絕執行；只能改用 `ccopt_design -cts`。

## CTS 的 WNS 不能當過關證據

- 一次 run CTS 後 −0.027、density 92.6%，繞線後 −3.89、341 個端點。加大 die 也救不了。
- 在任何 postRoute opt 之前先存一份繞線後 DB 並量時序，才分得出是繞線造成的，還是後面的 opt 弄壞的。該案的差距主要是實際繞線比 early global route 長很多，其次是 SI 耦合。
- CTS 本身突然變 −1 到 −5 ns、但 skew 和 latency 正常時，查 log 的 `CongRepair After Initial Clustering`。它曾把數百顆 cell 垂直搬過整排 macro。可關：`set_ccopt_property repair_congestion false`；單獨的效果未驗證。

## 輸出 path 卡住先看 flop 位置

- 輸出 path group 變差、放寬 period 也沒用：輸出 flop 被擺在離 pin 數百 µm 處。place 前用 region group 把輸出 flop 圈在 pin 旁即可。把輸入 flop 也圈進去反而退步。
- region 塞滿後，裡面的 flop 再放大會永遠放不進去，見 [innovus eco legalization traps](innovus-eco-legalization-traps.md)。

相關：[innovus postroute eco closing](innovus-postroute-eco-closing.md)、[placement draw variance and ab tests](placement-draw-variance-and-ab-tests.md)、[innovus floorplan cts pitfalls](innovus-floorplan-cts-pitfalls.md)、[innovus high density timing dead ends](innovus-high-density-timing-dead-ends.md)
