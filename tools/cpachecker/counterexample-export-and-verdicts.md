---
title: CPAchecker 反例輸出、allocator 模型（malloc@k）與 SV-COMP 判定比對
scope: tools/cpachecker
status: active
updated: 2026-12-28
tags: [cpachecker, benchexec, sv-comp, witness]
---

## 找不到 witness 或反例模型

- GraphML 預設可能是 gzip（`CEXExporter.compressWitness=true` 加 `.gz`），glob 要同時找兩種。
- SMT 公式和賦值由 `counterexample.export.formula`、`counterexample.export.model` 控制。`PredicateCPARefiner` 的真實錯誤分支會呼叫 `PathChecker` 加入這些資料，再由 `CEXExporter` 寫出。逾時或路徑不精確時可能沒有。
- 這個模型重建和 `analysis.checkCounterexamples`（另跑檢查）不同。做 A/B 診斷時，兩邊的輸出與檢查設定要相同。

## 讀 allocator 的模型

- `malloc@k` 不是回傳地址。失敗配置的編碼是 `ite(value != NULL, successful_alloc_address, NULL)`，那個非決定值只選分支。要追程式指標的 SSA 等式和 dereference 順序。
- 反例若先對 NULL 解引用再觸發 assertion，只證明分析模型走過配置失敗的分支，不能說存在合法 C 執行下的反例。
- 設 `memoryAllocationsAlwaysSucceed=true` 後變成 UNKNOWN，不算修復。

## 和 SV-COMP 標籤比對

- 正確性以官方標籤為準。k-induction 或其他工具一致，只是診斷線索，不能拿來改標籤。
- 外部結果分成：不一致（mixed）、與預期一致、與預期相反、沒有明確結果。一致反對預期的集合不要落進「沒有明確結果」。
- 比對 task／property 名稱和比對原始碼 hash 是兩種證據，報告時分開寫。
- 分開報原始 verifier 逾時、validator 逾時（inconclusive）、官方判錯和已獨立證實的正確。較嚴的 witness validator 不應直接當成研究基準的篩選條件。

## 讀 BenchExec 的 HTML 表

表內有結構化的 `const data` JSON。用 JSON parser 讀，從 tool metadata 找 status 欄位；不要用 regex 加寫死的欄位位置。

私人細節：用 `qmd.sh --private` 搜尋「CPAchecker 判定爭議」
