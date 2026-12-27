---
title: "Innovus Stylus：place／CTS 後 check_drc 上千假違規、timing graph backup dir 錯誤、IMPOPT-7027／IMPCCOPT-2215"
scope: domains/eda
tool: innovus
status: active
updated: 2026-12-28
tags: [innovus, stylus, check_drc, ignore_trial_route, IMPCCOPT-2215, IMPOPT-7027, TMPDIR, hold, checkpoint]
---

Innovus 25.1，用不到兩百顆 cell 的小 design 實測：

- place 與 CTS 後直接跑 `check_drc` 會報上千個假違規（預設上限 1000），因為訊號線只是 trial route（Minimum Area、Out Of Die 等）。官方 `TCRcom/check_drc.html` 有 `-ignore_trial_route`，加上後兩階段都是 0。`-check_only cell` 仍會檢查 cell 對 trial route，還剩約 200 個假違規，不適用。
- Stylus 文件在 `INNOVUS251/doc/UGcom`（User Guide）與 `TCRcom`（command reference）；`innovusUG`／`innovusTCR` 是 legacy 語法。Flowkit／Foundation Flow 文件沒有規定檢查點。
- Stylus 流程兩個常漏設定：沒放 IO pin 會讓 CTS 報 `IMPCCOPT-2215`（clk 圖不連通）且 `IMPOPT-665` 大量出現，`place_opt_design` 前加 `set_db place_global_place_io_pins true`；post-route hold 修正前要 `set_db timing_analysis_type ocv` 與 `timing_analysis_cppr both`，否則 `IMPOPT-7027` 擋下。
- `opt_design -post_cts/-post_route -hold` 印 `**ERROR: Failed to create timing graph backup dir .../innovus_temp_*/opt_timing_graph_* (error: Success)`：Innovus 25.1 預設把 `innovus_temp_*` 建在執行目錄（TMPDIR 指到 `./`）時發生；啟動前 `export TMPDIR=/tmp`（任何不在執行目錄底下的位置）就 0 個 ERROR，hold 結果不變。可寫進環境腳本：`TMPDIR=${TMPDIR:-/tmp}`。
- `set_dont_use [get_lib_cells */PAT] true` 在 Genus 與 Innovus 都可用；`set_db ... .dont_use` 在 Innovus 會報 `IMPDBTCL-248`。

## 合成結果
- 辨識 scan flop 以 liberty 的 `test_cell` 為準。沒做 DFT 時 Genus 仍可能用 scan flop 吸收 enable mux，需要時加 dont_use。
- 兩套 library 的合成 slack 不能直接比：其中一套 `.lib` 可能自動套用 wireload model。等 APR 後再比。
- 用沒有登入環境的帳號跑 Genus，缺 `USER` 會在啟動時中止，不是腳本的問題。

## CTS 與 routing
- `design_top_routing_layer` 要在 CTS 前設；到 routing 才限制可能遇到 `NRDB-2276`。
- 層數限得太低，CTS 曾出現 `eGR Steiner is invalid`。
- 拿掉 `route_special` 時 `check_drc`、`check_power_vias` 仍可能通過，要加 `check_connectivity` 才看得到未連接端點。
- hold 修不掉且 log 有 `Stopping hold fixing due to density exceeding max design density 95.000%`：floorplan 過密，要留插 cell 的空間。

## Checkpoint
- 缺 checkpoint 報 `IMPIMEX-7331`。
- 同一 session 再 read DB 可能出現 `IMPIMEX-7031`，重開後從 checkpoint 續跑。
- init 後重新 source init 的 read_mmmc 報 `IMPSE-110`。

私人細節：用 `qmd.sh --private` 搜尋「innovus physical check points」。
