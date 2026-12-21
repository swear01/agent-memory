---
title: CVSD Lab 的 Innovus floorplan、MMMC、繞線與 CTS 陷阱
scope: projects/ntu-cvsd-adfp
status: verified
updated: 2026-12-22
---

## Innovus `IMPFP-7235`／`IMPFP-7237` 的 placement pitch 設定

- Lab5 的 placement pitch 是 x 0.46、y 0.41，不是 row height。
- 用 `get_snap_grid_info -type placement` 讀 `-pitch_x`／`-pitch_y`／`-origin`。
- 保留 `floorPlan -r` 的 core，將 die 上角調到 placement grid，再用 `floorPlan -b die io core` 一次設好。
- Site 取 `top.fPlan.rows.site.size_x`，不是 head.sites 的第一個 corner。
- 用 `dbGet -p2 top.insts.cell.name RF2SH64x16` 找 SRAM；25.1 用 `dbSet $inst.pStatus fixed`。

## Innovus 截圖缺 64-bit libXp.so.6

- 需要圖時，gups 的課程 Innovus 可用 `xvfb-run -a innovus -files <tcl>`，搭配 `gui_dump_picture`。
- DVLab 的舊實測缺 64-bit libXp.so.6；i386 套件不能補。

## 以為 MMMC min corner 全是 −40°C

- 課程 kit 的 SRAM fast lib 是 `RF2SH64x16_fast@0C_syn.lib`（`nom_temperature 0.000`、1.32 V）。
- std cell `fast.lib` 與 IO `tpz013g3lt` 是 −40°C，所以 min delay corner 混了溫度。
- 130 nm 下越冷越快，SRAM 路徑的 hold 略偏樂觀。
- kit 目錄只有 slow／typical／fast@0C 三個 SRAM lib，沒有 −40°C 版。原因未查證；不要說成「compiler 只提供 0°C」。

## 照講義開 Timing Driven 繞線就停在 NREX-87

- 課程 mmmc 的 RC corner 在 ADFP 20.15 與 gups 25.1 上，都會讓 NanoRoute 的 in-route extraction 報 "Inconsistent techfiles"。
- 只開 timing-driven（SI 關掉）也一樣。
- 照講義的退路是關掉 Timing/SI Driven。post-route 用 `setExtractRCMode -engine postRoute -effortLevel low`，optDesign 仍能把 setup/hold 修到正值。
- 25.1 的 `ccopt_design` 會拒絕 PODv2 DB，要改用 `clock_opt_design`。
- Lab7 腳本與兩台機器的結果在 CVSD2026 repo 的 `lab7/`。

## 解釋 Lab7 結果前沒先數實物

- Clock Tree Debugger 那串主幹 buffer，是因為產生的 `ccopt.spec` 帶有 `target_insertion_delay 2.000`（等於 pre-CTS 的 `set_clock_latency 2`）。
- 但 CTS 用的 SDC 已刪掉 latency，所以 2.000 的來源未查證。
- 要先讀 spec 和 `out/cts_trees.rpt`（gups：21 buffer、depth 7、16 leaf net），不要直接推論。
- gups 的繞線一開始 antenna 就是 0，`CHIP_pr.v` 裡 `ANTENNA` 0 顆、`TIEHI` 3 顆（都在 SRAM BIST）。
- 說「有插二極體」之前，要先用 `grep -cE '^\s*ANTENNA\s'` 數過。
- SRAM pin 缺 `ANTENNAGATEAREA`（IMPLF-200），所以 antenna 0 不包含這些 pin。
