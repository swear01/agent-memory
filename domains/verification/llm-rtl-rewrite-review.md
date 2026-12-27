---
title: "LLM 改寫的 RTL 通過驗證，不代表保留了原設計"
scope: domains/verification
status: active
updated: 2026-12-28
---

# LLM 改寫的 RTL 通過驗證，不代表保留了原設計

- **checker 1 秒就 PASS，候選卻是空殼。** riscv-formal 的 `insn_add` 用設計自己經 RVFI 回報的 `rs1_rdata`、`rs2_rdata` 算期望值，把來源和結果全部固定為零也會通過。加上非零運算元、相依指令序列的 cover。
- **`reg_ch0` 擋不住全零候選，** 它只在先寫後讀的條件成立時檢查。對同一份候選分別跑多個上游 task，比把各 task 的 assumptions 合併安全。
- **請 LLM 審查時要給 unified diff。** 只給原版和候選 RTL 時，LLM 分析漏掉候選刪掉整段 checker 和 assumptions；給 diff 才指出來。候選自稱「保留 formal checks」不算證據，行號也要人工核對。
- **原版未完成、候選很快通過，不能當加速。** 兩者不是同一個義務。cell 數減少也不等於求解變快。
- **上下文太大。** `rvfi_macros.vh` 約 780 KB，只有 formal 工具需要。不送給生成模型後，request 從約 979 KB 降到 146 KB。
- **`finish_reason=length`。** high reasoning 加 16K 輸出上限可能全花在推理；同一題改成 64K 才得到可檢查的候選。
- **參數還在，實作卻不理它。** 候選可能只支援 wrapper 用的那組值，例如把 `PROGADDR_RESET` 改成 4 就和原核心分歧。至少改一個參數重跑對照。
- **要求「儘量簡化、不要改寫」不夠。** 模型要交出完整檔案時仍會大幅重寫，並改了 trap 時序。每次只要一處小 diff、先說明刪掉的狀態為何無關，較合理但**未驗證**。刪掉的若是固定參數下本來就會被消去的分支，求解也不會變快。
- **模型拒答。** 經 API 請 Claude Opus 5.5 改寫整顆開源 CPU，多次回 `refusal`（類別 `cyber`）；同一提示交給 Sonnet 5.5 就能產出，縮成單一 assertion 時 Opus 曾成功。備援模型的候選不能算成原模型的成績。

私人細節：用 `qmd.sh --private` 搜尋「LLM 改寫 RTL」。
