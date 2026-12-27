---
title: "DC 合成後 gate-level simulation 陷阱（含 ASAP7）"
scope: domains/eda
status: active
updated: 2026-12-28
---

# DC 合成後 gate-level simulation 陷阱（含 ASAP7）

卡死、X 與時序違規的分類見 [gate level sdf sim debug](gate-level-sdf-sim-debug.md)；`-gate_clock` 後出現上千萬筆 `$width` 見 [gate level sdf sim debug clock gate latch](gate-level-sdf-sim-debug-clock-gate-latch.md)。

- **RTL 對、netlist 漏 ROM 值。** DC Y-2026.03 仍以 `VER-281` 忽略 `initial`／`$readmemh`。改成可合成的常數表。
- **Agent 自測與 STA 通過，固定 grader 的 gate sim 全 X。** 查未 reset 的 state。驗收用固定的 mapping 指令與 library 重跑，加 X／Z 檢查；`compile_ultra` 的自測 netlist 不能代替。
- **功能通過卻漏 timing arcs。** VCS 明確編譯原始 UDP，用 `-override_timescale=1ns/1fs +maxdelays -negdelay +neg_tchk`。
- **新舊寫法並跑比對，開機頭幾拍報 mismatch。** 新寫法可能較早得到確定值，`!==` 會把舊值的 X 判為不符。跳過參考值含 X 的拍數，並放寬列印上限，否則看不出後面有沒有真的錯。
- ASAP7：部分 cell（FAx1／HAxp5 等）的 SDF IOPATH 可能不匹配，`set_dont_use [get_lib_cells */FAx1_ASAP7_75t_R]` 可排除，但會改變 cell policy 基準。DC／LC Y-2026.03 的 `write_lib -format verilog` 回 UIL-23，不能靠它產生 timing model。
- 修正 SDF 對不上的 timing check 時保留負限值，並用反例確認檢查還有效：reset 啟用時 D 切換不報；D 或 reset release 移進違規窗時必須報。
- testbench 用的 DRAM 行為模型含 `string` 時 DC 報 `VER-700`。直接從 file list 拿掉會留下 unresolved module；要先切出真正的硬體介面。
