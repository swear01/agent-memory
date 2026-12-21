---
title: NeuroAbs keep-or-X decision 實驗（PicoRV32、rIC3）的已驗證結果與卡點
scope: project
project: rtl-relate
status: active
created: 2026-10-22
updated: 2026-12-22
tags: [neuroabs, picorv32, ric3, cegar, decision-model, gpt-6-luna, deepseek]
---

- **Yosys 0.68 移除 `abc -fast`。** 公開 PicoRV32 template 先 `proc`、`delete t:$print`，輸出 AIGER 前 `setundef -anyseq`，`sim` 前 `chformal -lower`。作者 `add_input*` 將原始 'bx 變顯式輸入，該 setundef 契約下等價。
- **NeuroAbs 原 SMT checker 不支援 part-select／concat target、`|{...}`、`$signed` 及縮排 if。** 遇到前端例外時，先補上表示法，並保留 rejected 結果。
- **CEGAR refine 的舊 port list 或重複文字，可能再次覆蓋輸入。** 核對時按原行和 word boundary 比對。
- rIC3 的 BTOR2 portfolio、kind 設定與 `--cex` panic 見 [rIC3 portfolio 設定與 CEX panic](ric3-bitlevel-kind-and-cex-panic.md)。
- 單一 branch 的 keep-or-X 沒有減少 COI state。九題 sample 的全 X 或 LLM arms 沒有普遍收益。模型 fallback 混合集已由使用者決定不重跑。
- PicoRV32 register file 的 `cpuregs_rs1/rs2` 可在 insn check 用 `$anyseq`，x0 仍為 0，以 `check_implies` 門檻核對。此次 state 降低且 rIC3 加速；保障條件依 property 而定。
- Piccolo／Flute 的 ILA 處理見 [Piccolo／Flute ILA refinement](piccolo-flute-ila-refinement.md)。
- Evidence 在 repo `results/decision_experiment/`、`results/fine_gpr_choices/` 及相關 archived runs。Luna A1–A3 當輪未執行，不能用 DeepSeek 結果代稱。
