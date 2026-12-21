---
title: PicoRV32 候選的 assertion 行為與驗證陷阱
scope: project
project: rtl-relate
status: active
updated: 2026-12-22
---

# PicoRV32 候選的 assertion 行為與驗證陷阱

## 面積或多數 bounded PASS 不是原版行為涵蓋率

- 固定 PicoRV32/riscv-formal、wrapper/defines 和 86 個 assertions，cover、手寫 sby、相關 tasks 分開。
- ALTOPS 簡化 M 算術；generic cells、真實算術 mapped area、RVFI/ALTOPS mapped area 和 solver 時間不可互換。
- `RISCV_FORMAL_BLACKBOX_REGS` 是 upstream 機制，欠跨指令 register RAW；DC 不能綜合 `$anyseq`。
- 82/86 bounded PASS 中仍有已刪 minstret 的案例，需核非 trap 和 assertion precondition covers。

## 刪 M/PCPI 後散出 CSR trap

- 一開始懷疑單埠 register file，之後以只刪 M 和只換單埠兩個控制實驗定位。
- 固定 `WITH_PCPI=0` 會改未知指令的 wait/timeout，使部分 trap 提早進 RVFI。
- `csrw_mcycle_ch0` 有第 15 拍反例；另一條 CSR 同拍仍可達。
- 另有模型實作把 trap 的 rs1 address/value 清零，使未對齊 read/write 的 checker 重算錯。原樣模型、格式恢復及人工修理要分開記。

## Jasper / SBY 報假反例

- `expect pass,fail` 可使 SBY FAIL exit 0，所以要讀 task status。
- Jasper 匯入同 checker/wrapper/defines，用 `assume -constant checker_inst.<signal>` 保留 `rvformal_rand_const_reg` 的任意但全 trace 固定，涵蓋 `insn_order`／`register_index`。漏掉時六個 register/PC/order 原版題會假 FAIL。
- 固定條件下原版 86/86 bounded，候選 05 為 72/86；14 FAIL 包含 M 和 CSR，不是等價證明。
- 重跑入口為 `experiments/picorv32_majority/`。不要把一般 CI 說成候選正式驗證。

## 候選的 solver 時間比較

- 候選 FAIL 較快，或並行從 4 改 6，都不能直接報為 solver 加速。
- 要核同題同結果、固定並行，相同定義的 solver 與 session time，另外報失敗／timeout／未落盤。
- 現有單次類別比較與少量配對不足以宣稱穩定整體加速。
- 使用者已暫停新呼叫和改版；原 raw logs 非全部在 Git。先讀 repo 及原收尾，勿依歷史下一步自行再跑。

## ADD freestyle pilot：上下文與 property 陷阱

- 完整上游 PicoRV32 `picorv32.v` 是 3,049 行；riscv-formal 的 `rvfi_macros.vh` 單檔約 780 KB。
- macro 對 formal elaboration 必要，對目標 ADD 改寫的生成上下文可排除。整個 macro 一併送給 DeepSeek Flash 時，第一輪 request 約 979 KB。
- 保留完整 CPU、wrapper、`rvfi_insn_check`、`insn_add` 和 SBY 設定，排除 macro 後 request 約 146 KB。
- 上游 `insn_add_ch0` 用 RVFI 回報的 `rs1_rdata`、`rs2_rdata` 算出 `spec_rd_wdata`。
- 第二輪候選移除暫存器檔，把兩個來源值與結果都固定為零。原 checker 在這份候選上的 Z3 BMC 約 1 秒 PASS，cover 確認第 20 拍 `check && spec_valid && !trap` 可達。
- 但這不是原 CPU 的有效抽象：非零暫存器來源值及其他合法指令軌跡不再保留，另有七個原始 module 宣告缺失。
- 原設計的同一 Z3 BMC 在第 20 拍求解約 5 分 37 秒仍無結論而停止。不可拿候選 1 秒與原版未完成時間宣稱 sound speedup。
- `reg_ch0` 只在先前寫入和後續讀取條件成立時檢查一致性，無法單獨排除全零候選。對同一份候選跑多個獨立上游 task，並加上非零運算元與相依指令的 reachability 檢查，比把不同 task 的 assumptions 直接合併安全。
- 在 riscv-formal commit `c992aa61fdfe0846c5ed90324c596202a1c69b76` 的 `cores/picorv32/checks.cfg` 執行 `python3 ../../checks/genchecks.py`，會產生 87 個獨立 SBY 任務：70 個指令檢查（RV32I 37、M 8、C 25）、16 個其他 BMC 檢查、1 個 cover。
- `cores/picorv32/` 另外追蹤的 `complete.sby`、`honest.sby`、`cover.sby` 不在這 87 個生成任務內，也不是 `make checks` 的清單。
- 上游 SBY 原用 Boolector；本地可攜 task 只換成 Z3 並調整路徑。
- 詳細來源、命令、候選與審查頁見 project `docs/reports/picorv32_pilot.md` 與 `experiments/picorv32/`。

## Opus 5.5 medium：單一 assertion 的 partial model 與 core-only 封裝

- 在相同 frozen `insn_add_ch0`、wrapper 與原始碼下，`claude-opus-5-5` medium 使用額外的激進簡化提示，重寫出 370 行主 `picorv32` module（原主 module 為 2,106 行）。
- 原始模型輸出另含七個未使用的輔助 module（全檔 1,319 行）。core-only 衍生檔只去掉這七個 module、保留原有檔頭與主 module（442 行），已逐位元組比對確認主 module 相同。
- core-only 和完整候選是替代編譯來源，不能同時編進同一設計。
- 與 Sonnet 候選相比，模型、effort 和新增提示同時改變，差異不能只歸因於模型能力。
- 主核心保留取指、32×32 暫存器檔、部分 RV32I ALU 及 RVFI ADD，移除 compressed、load/store、branch/jump、PCPI M 與 CSR 執行路徑並改變退休時序；介面仍保留供 frozen wrapper 使用。
- 驗證結果只針對**此受限模型的 assertion**：原 checker frontend PASS；同一 Z3 BMC depth 21、skip 20 在模型原版 PASS；模擬 RVFI 回報 `ADDI x1,5; ADDI x2,7; ADD x3,x1,x2` 的 5+7=12；以 RVFI 寫回值突變使 checker FAIL，JasperGold 找到第 20 拍非零 ADD cover。
- 這不能證明原 PicoRV32 的行為包含、等價或 refinement，也不能把原版長時間未完成與此模型短時間 PASS 解讀成同一義務的加速。
- 結構計數（同一 Yosys 0.69+post 展開流程）：原始版／Opus 候選 generic cells 為 1,359／248、`$dff` 為 171／31。這是結構計數，不是標準單元面積或求解難度。
- 審查時要區分 review workflow 成功執行與 inline finding。對 decoder 的修改建議應先對照 ISA，例如 OP-IMM `funct3=111` 是合法 `ANDI`，不能誤判為非法。
- 公開素材見 project `docs/reports/picorv32_pilot.md` 與 `experiments/picorv32/candidate-opus-5-5-medium/`；完整工具 log 仍在 Git 忽略的結果目錄，沒有隨 repo 發布。
