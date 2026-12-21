---
title: GUPS EDA Final Project 工作站與 GUI 工具陷阱
scope: projects/ntu-gups
project: ntu-gups
status: active
created: 2026-12-21
updated: 2026-12-22
tags:
  - ntu-gups
  - innovus
  - genus
  - verisium
---

# GUPS EDA 工作站與 GUI 工具陷阱

工具版本：Innovus/Genus 25.10，Xcelium 25.03，Verisium Debug 25.03。


- `get_db rows`、`get_db designs .core_bbox`（`{15.5 15.12 141.36 131.04}`）、`cts_max_fanout`、`report_clock_trees/report_skew_groups -summary` 可用；hold 報告是 `hold_hold.summary.gz`。
- `route_design_top_routing_layer` 已過時（NRIF-91），用 `design_top_routing_layer`。
- Verisium：`cd sim/rx && verisium_debug -lwd xcelium.d -db ida.db &`，Hierarchy 分頁 tb → i_uart_rx 加訊號。參考圖要裁掉底部 value bar，否則會露出第 3 個 byte 答案。
- Genus GUI：有 DISPLAY 時 `genus` 直接開視窗。`syn.tcl` 最後一行改成 `if {![info exists KEEP_GUI]} { exit }`，學生 `set KEEP_GUI 1; source ../scripts/syn/syn.tcl` 後 GUI 不會關。Schematic：Tcl `gui_sv_load [get_db designs]` 實測可開，`gui_snapshot_sv -png -overwrite f` 存圖（實際輸出是 GIF，611×451）。選單路徑「Design Browser 右鍵 Hier Cell → Schematic View (Module) → In Main」只依 25.1 GUI guide 文件（`GENUS251/doc/genus_gui/design_browser_topics_re_Design_Browser_Component_Hier_Cell.html`）記載，未實際點過。
- 在 `genus -files x.tcl` 裡用 `vwait` 會卡住不進事件迴圈；用阻塞的 `after N` 即可。
- 遠端 X11（MobaXterm）視窗：用 Windows `SetCursorPos`/`mouse_event` 點擊座標要以截圖原始像素 ×1（視窗 rect 為實體像素），y 約偏一列；Qt 右鍵選單不會出現在 `CopyFromScreen` 截圖裡。能用工具自己的 snapshot 指令就別用滑鼠驅動。另見 [[interactive-desktop-screenshot]]。
- 正式教材使用 MobaXterm。舊 VcXsrv/PuTTY 路徑的 fixed display 178 造成 `remote port forwarding failed for listen port 6178`，只能同時一人。網站獨立指南與課程包須各查實際發布。截圖只取目標視窗，避免拍入私人內容。
