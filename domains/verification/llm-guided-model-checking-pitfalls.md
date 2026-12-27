---
title: LLM 輔助模型檢查：候選零注入、request 過大與輸出格式的陷阱
scope: domains/verification
status: active
updated: 2026-12-28
tags: [llm, model-checking, invariant, btor2, smt]
---

# LLM 輔助模型檢查：候選零注入、request 過大與輸出格式的陷阱

- IC3IA 的 refinement 到達自訂上限時只能回 `unknown`，而且原本找得到的 SAT 也可能變成 `unknown`，不能用來宣稱沒有反例。
- **加了 hint constraint 後得到 UNSAT，不等於原模型安全。** 對原始模型檢查 Init ⇒ Inv、Inv ∧ Trans ⇒ Inv′、Inv ⇒ 安全性。猜測的公式只當 IC3IA 的初始 predicate，就不會造成假 UNSAT。
- LLM 建議刪 literal 時，少 literal 會擴大 cube、加強否定 clause；被拒絕不能直接解讀成可達。
- **LLM 產生合法候選，流程卻回報零注入。** 先查產生、解析、篩選、去重、下游消費是否讀同一層 schema（例如 `form` 在 wrapper 內，篩選器卻讀外層），不要先怪模型。LLM 整批都沒參與、注入路徑與 CTI prompt 見 [候選注入](llm-predicate-and-cti-injection.md)。
- **prompt 看起來很短，API 用量卻很大。** 檢查實際序列化的 request 各欄位大小。可能有一個描述欄位夾帶整份設計。省略或截斷時保留截斷標記。
- BTOR2 檔末行缺 newline 時 parser 可能報錯。這是輸入失敗，不能從相鄰的 solver 摘要補出 verdict。
- 解析 SMT 不變式時依實際 sort 處理。把外層已是 Bool 的公式再和 `#b1` 比較，會報 Bool／BitVec 型別不相容。

速度比較規則見 [和傳統 solver 比較](llm-prover-vs-solver-evaluation.md)。
