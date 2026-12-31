---
title: EDA GUI 與截圖：Innovus／Genus／Verisium 查詢指令、SimVision、從 Windows 用 X11
scope: domains/eda
status: active
updated: 2026-12-31
tags: [innovus, genus, verisium, xcelium, simvision, stratus, gui, windows, x11, vcxsrv, mobaxterm]
---

版本：Innovus/Genus 25.10、Xcelium 25.03、Verisium Debug 25.03。

## Innovus（Stylus）

- 可用的查詢：`get_db rows`、`get_db designs .core_bbox`、`cts_max_fanout`、`report_clock_trees -summary`、`report_skew_groups -summary`。hold 報告的檔名是 `hold_hold.summary.gz`。
- `route_design_top_routing_layer` 已過時（NRIF-91），改用 `design_top_routing_layer`。

## Verisium

在模擬目錄執行 `verisium_debug -lwd xcelium.d -db ida.db &`，在 Hierarchy 分頁展開 testbench 到 DUT，再加訊號。

## Genus GUI

- 有 DISPLAY 時 `genus` 會直接開視窗。腳本最後寫 `if {![info exists KEEP_GUI]} { exit }`，要留著視窗時先 `set KEEP_GUI 1` 再 source。
- 開電路圖：`gui_sv_load [get_db designs]`。存圖：`gui_snapshot_sv -png -overwrite f`，實際輸出是 GIF。
- 選單路徑「Design Browser 右鍵 Hier Cell → Schematic View (Module) → In Main」只來自 25.1 文件，未實際點過。
- 在 `genus -files x.tcl` 裡用 `vwait` 會卡住，不進事件迴圈；改用阻塞的 `after N`。

截圖優先用工具自己的 snapshot 指令，不要用滑鼠驅動。

## Stratus HLS 與 SimVision

- Stratus IDE 25.01 的表格欄位是 `# Children`、`# Src Locs`。舊版教材寫的 `# Ops` 找不到是版本差異，不是設定錯誤。
- 各 config 的資源數可從該 config 的 `stratus_hls.bdr` 解析，不必逐頁截 GUI。
- SimVision Tcl 設定兩個量測點：`waveform baseline set -time <t1>`、`cursor set -using TimeA -time <t2>`。

## 從 Windows 用 X11 開遠端 GUI

- **VcXsrv。** 用 MIT-MAGIC-COOKIE 加 reverse tunnel，啟動腳本的 `RemoteCommand` 預設開 `xterm`。
- **`remote port forwarding failed for listen port <port>`。** 固定的 display 號碼同時只能給一條連線用。第二個人或第二條連線會失敗，改用 MobaXterm 自動分配。
- **測試 X11。** 遠端沒有 `xclock`、`xeyes` 時用 `xterm`；再看有沒有 `xwininfo`、`xdpyinfo`、`Xvfb`。
- **開 Innovus。** source Cadence 環境，到 run 目錄執行 `innovus -stylus`。沒看到視窗先試 `gui_show`。在 Xvfb 下也能啟動。

## 自動點擊與截圖

- 用 Windows 的 `SetCursorPos`、`mouse_event` 時，座標就是截圖的原始像素，y 約偏一列。
- Qt 的右鍵選單不會出現在 `CopyFromScreen` 的截圖裡。
- 只截目標視窗，避免拍到其他私人內容。

## Innovus：Floorplan Mode 下 placement 違規但 DRC 為零

不要把 `check_place` 的違規 instance 數、`check_drc` 的幾何違規數和資料庫 marker 總數混用。先核對 checkpoint、供電軌是否真的存在（不是只看顯示圖層），再用同一份 netlist、floorplan 與 power ring 分支做對照。一路先做 Follow Pins，另一路只留 ring 作診斷，兩邊各自執行：

```tcl
set_db place_design_floorplan_mode true
place_design
check_place reports/x3_check_place.rpt
check_drc -out_file reports/x3_drc.rpt
```

25.10 的一次實測：兩邊都跳過 legalization，皆有 253 個 instance 違規。有 rails 時 891 筆 DRC（757 SHORT、134 OFFGRID）全涉及 Metal1 電源線；只有 ring 時為 0。交換檢查順序仍是 891。這些數字不是標準答案。零 DRC 不能證明電源完整，也不能反推某次操作漏做 Follow Pins；另查連通性及原始報告。
