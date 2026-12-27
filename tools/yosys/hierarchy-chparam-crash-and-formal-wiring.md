---
title: "Yosys：hierarchy -chparam 崩潰、AIGER 流程的版本差異"
scope: tools/yosys
status: active
updated: 2026-12-28
---

# Yosys：hierarchy -chparam 崩潰、AIGER 流程的版本差異

- **`hierarchy -chparam` 觸發 `rtlil_bufnorm.cc:681` 的 `modules_.count(module->name) == 0` assertion。** 在 Yosys 0.69（含 YoWASP 版）讀 ZipCPU/wb2axip `2e8d3bc2` 的 `axilxbar.v` 可重現，只改 `C_AXI_ADDR_WIDTH=16` 或只改 `OPT_LOWPOWER=0` 都會。這是工具崩潰，不是設計不合法。做法：寫一個保持原頂層 ports 的 wrapper，在 instance 上設參數，再 `hierarchy -check -top <wrapper>; proc; check`，不用改上游檔案。
- **Yosys 0.68 移除 `abc -fast`，** 舊的 AIGER 腳本要改。
- 輸出 AIGER 前先 `proc`、`delete t:$print`、`setundef -anyseq`；`sim` 前先 `chformal -lower`。`setundef -anyseq` 會把 `'bx` 變成任意輸入，要確認符合原題的語意。

私人細節：用 `qmd.sh --private` 搜尋「hierarchy -chparam」。
