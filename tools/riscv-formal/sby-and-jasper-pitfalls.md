---
title: "riscv-formal：SBY 結果判讀、Jasper 假反例、任務清單與巨集改名"
scope: tools/riscv-formal
status: active
updated: 2026-12-28
---

# riscv-formal：SBY 結果判讀、Jasper 假反例與任務清單

- **SBY 任務失敗，exit code 卻是 0。** 產生的任務帶 `expect pass,fail`。判讀要看 task status，不看 exit code。
- **改用 JasperGold 時，register／PC／order 類題目在原版設計上就 FAIL。** `rvformal_rand_const_reg` 要是任意但整條 trace 固定的值。對 `insn_order`、`register_index` 等訊號下 `assume -constant checker_inst.<signal>`，漏掉就是假反例。
- **Jasper 可直接讀 RTL、wrapper 和 checker，不需要 Yosys。** `.sby` 不能當 Jasper 腳本，要把巨集、檔案清單、clock 與 reset 轉成 Tcl。2025.03 在 Ubuntu 26.04 會拒絕啟動，加 `-allow_unsupported_OS` 後可用。
- **Jasper 跑 ADD、MUL 遲遲不結束。** 它在做無界證明，`.sby` 只查固定拍數。用 trace bound 對齊各 task 的拍數，結果記成 bounded pass。
- **Boolector 引擎出現 `BrokenPipeError`，沒有 formal 結論。** 套件庫的 Boolector 1.5.118 的 `-i` 只支援 SMT1，而 `yosys-smtbmc` 用 `boolector --smt2 -i`。用一個必為 sat 的小 SMT2 題目確認：加 `-i` 回 `unknown`、不加回 `sat`，就是版本太舊。改用 Z3。
- **任務清單。** 在 `cores/picorv32/` 執行 `python3 ../../checks/genchecks.py`，在 commit `c992aa61` 會產生 87 個 SBY 任務：70 個指令檢查（I 37、M 8、C 25）、16 個其他 BMC、1 個 cover。`complete.sby`、`honest.sby`、`cover.sby` 不在內。上游用 Boolector，換成 Z3 要註明。
- `RISCV_FORMAL_BLACKBOX_REGS` 不檢查跨指令的 register RAW。
- PicoRV32 固定 `WITH_PCPI=0` 會改變未知指令的 wait／timeout，使部分 trap 提早出現在 RVFI。只改一個選項的對照可以定位，不要先怪暫存器檔。
- **對巨集（`rvfi_macros.vh`、nerv）做 token 級改名後壞掉。** 很多 `` `define `` 以空行結尾，刪空行會讓後面的 `` `else``/`` `endif`` 被吞進 macro。`` `` `` token pasting（`rvfi_``name`、`rvfi_csr_``NAME``_rmask`）展開時會拼出原名，被拼出的名字和 macro 引數都不能改。
- trap 時把 `rs1` 的 address／value 清零，會讓未對齊讀寫的 checker 算錯。
