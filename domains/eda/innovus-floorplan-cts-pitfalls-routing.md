---
title: "Innovus：NREX-87 沒繞完、最佳化改壞網表與輸入檔陷阱"
scope: domains/eda
tool: innovus
status: verified
updated: 2026-12-28
---

# Innovus：NREX-87 沒繞完、最佳化改壞網表與輸入檔陷阱

## `NREX-87`（Inconsistent techfiles）

- 症狀：`routeDesign` 做完 track assignment 就停，流程照樣往下走。之後的時序、DRC 與 postRoute opt 全建立在沒有 detail route 的 DB 上。
- 檢查：每次 route 後在 log 找 `NREX-87`，並確認有 `Start Detail Routing`。兩者都過才採信數字。
- 原因：RC corner 只有 Simplex 格式的 `-qx_tech_file`，沒有 QRC techfile，timing-driven 繞線中途抽取失敗。
- 有效：從 view definition 整行拿掉 qx tech file，或關掉 timing-driven（`routeWithTimingDriven false`）與 SI-driven。前者修好後，同一 DB 開關 timing-driven 結果相同，不必再追這個差異。
- 無效：只把抽取 `effortLevel` 設 low；把 `-qrc_tech` 指到同一個 `.tch`；用 `update_rc_corner` 給空字串（會被當成檔名）。
- 修好後停在 `NRDR-30`（DRC 太多提早結束），問題在擺放密度。

## 最佳化改寫網表

- `place_opt` 的 restructure 或 area reclaim 可能產生輸出接回同一顆 FF D 的 x／~x 迴圈，四態模擬 reset 清不掉。`setOptMode -opt_enable_restructure false` 可避開（時序會變差）。每份輸出的 netlist 都掃一次，並至少跑一個 gate-level pattern。
- `optDesign -preCTS` 後仍剩 max_fanout：GUI 的「Max Fanout」對應 `setOptMode -fixFanoutLoad true`。

## Macro pin

- router 可能把別顆 macro 的 pin 金屬當中繼點，connectivity 與模擬都看不出來，黑盒 LVS 只有時候會報。檢查與修法見 [macro pin feedthrough open](macro-pin-feedthrough-open.md)。
- 說「有插 antenna diode」前先在 netlist 數顆數。macro pin 缺 `ANTENNAGATEAREA`（`IMPLF-200`）時，antenna 0 不包含這些 pin。

## 輸入檔與指令

- 合成用 SDC 直接給 Innovus：`set_dont_touch_network` 會鎖住 clock net 不能加 buffer，latency 變成數倍、hold 大幅違例；`set_ideal_network` 也會讓結果失真。拿掉這兩種和合成專用指令即可。
- 混用 corner 前逐一看每個 `.lib` 的 `nom_temperature`／電壓；同名 min corner 的 library 溫度可能不一致。
- `setDontUse {A* B*} true` 用大括號包多個 pattern 會沒生效也不報錯。分開寫，並數輸出 netlist 的 instance；dont_use 只擋新插入。更多見 [innovus tcl silent noops](innovus-tcl-silent-noops.md)。

## 判斷跑完沒

- 等 `--- Ending "Innovus"`。只比對 `Ending` 會在 log 前段命中。
- stdout 導到檔案時有緩衝，中途的 WNS 可能到結束才寫出，早停監看等於沒用。印完判斷用的數字後 `flush stdout`。

相關：[innovus floorplan cts pitfalls](innovus-floorplan-cts-pitfalls.md)、[innovus postroute rc coverage](innovus-postroute-rc-coverage.md)、[innovus route drc loop spread](innovus-route-drc-loop-spread.md)
