---
title: CVSD SCE 的 DC 參數化 RTL 匯入
scope: projects/cvsd-final-sce
status: verified
updated: 2026-11-29
---

# CVSD SCE 的 DC 參數化 RTL 匯入

把 SCE255 的多模組 SystemVerilog 接入 `02_SYN` 時，DC Y-2026.03 的 `read_file -format sverilog` 雖然印出 Presto 成功，`elaborate SCE` 仍報 `LBR-0`，`link` 再報 `sce255_banks`、`sce255_compact63_write` 未解析（`LBR-1`、`LINK-5`）。直接讓該腳本跑完可能留下少了實體 SRAM 的網表，DC 腳本錯誤也可能伴隨 shell exit 0。

以同一份 file list 執行 `define_design_lib WORK -path ./work`、`analyze -format sverilog flist.sv`、`elaborate SCE`、`current_design SCE`、`link`。為 `g4_book.svh` 提供 include 搜尋路徑，並定義 `SYNTHESIS` 排除觀測用斷言。檢查每步成功及 `get_cells -hierarchical -filter {ref_name == sram_1024x8_t13}` 的數量。SCE279 的 SCE255 `4df8e6c` 在同版 DC 重跑後，兩個參數化實例皆展開，link 確認 24 顆原名原版 SRAM。保留原 `slow.db`、`_slow_syn.db`、SDC 和 compile pass，並在批次退出時檢查 mapped netlist、DDC 和 SDF 都有內容。
