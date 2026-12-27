---
title: RTL 轉 AIG：商用工具的 generic netlist，以及大型開源 RTL 的坑
scope: domains/eda
status: active
updated: 2026-12-28
tags: [genus, design-compiler, abc, aiger, yosys, NVDLA, Vortex, CVA6]
---

不用 Yosys 時：Genus `syn_generic` 後 `write_hdl -generic`（最快，可設 `max_cpus_per_server`），或 DC 輸出 GTECH netlist；改寫成簡單閘後用 ABC `strash; comb; write_aiger`，不再合成。

- 自寫轉換器時，加法器等 cell 有兩個輸出（`S`、`CO`），只處理單一輸出會漏。
- 每次交付都查未驅動 net 是否為 0。不是 0 時先找沒解析的 DesignWare 黑盒，讓 DC 一起合成。

## 大型開源 RTL（DC 2022.12、Yosys 0.69）

- **DC 對整顆 NVDLA 跑不完**，時間耗在 `uniquify`，拿掉後又耗在 `ungroup -all -flatten`。改成逐 partition 做：m、a 在 30 分鐘內，o、p 要 72–80 分鐘，c 兩小時仍未完成。
- NVDLA 的 partition 檔含 C 前處理指令，DC 報 `#ifdef` 語法錯，要先用 `cpp` 展開。
- **Vortex 的 interface array，DC 和 Genus 都不收**；先過 sv2v 也不行，它輸出的寬度是壞的。
- CVA6 單核可以過，但要補抓 submodule，並排除 DC 不能解析的 ECC SRAM 變體。

## 用 Yosys 流程時

- `expose -evert` 不加選擇會把大量內部訊號變成 PO（一個 16 核設計有 955 萬個，只留真正邊界後是 52 萬）。
- ABC 的 `comb` 會讓每個 latch 的 D 端成為 PO，核對 PO 數時要扣掉。
- ABC 讀不了 BLIF 裡的 `$_DFF*`、`$mem_v2`、`$print` subckt。先把 enable、同步 reset 改成 D 前的 mux，移除 `$print`，再 `read_blif`。
- Yosys 0.69 不收迴圈上界依賴資料的 `for`（例如 NVDLA 的 `NV_DW_lsd.v`），要換成等價的常數上界寫法。

HWMCC 檔案變成 0 個 AND 見 [HWMCC 的 bad state](logic-optimizer-benchmark-scale.md)。