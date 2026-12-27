---
title: CPAchecker predicate analysis：初始 predicates 沒效果、refiner 沒被呼叫與 C 表達式轉換的陷阱
scope: tools/cpachecker
status: active
updated: 2026-12-28
tags: [cpachecker, predicate-abstraction, cegar, cdt, smt]
---

## 給了初始 predicates 卻沒有效果

- 讀檔失敗時可能只記警告就繼續執行。找 `Could not read predicate precision from file`、`Could not read predicate map`。
- 開 `log.level=FINEST` 並保留 `log.file`（預設 CPALog.txt）。主控台由另一個 `log.consoleLevel` 控制，`log.truncateSize` 會截短單一訊息。
- 看 `Initial precision is` 裡 global、function、local、location-instance 的分佈。查詢過 precision 不代表 solver 真的用到。

## 自訂的 refiner 沒有被呼叫

設定裡有 PredicateCPA，不代表走 CEGAR。termination 轉 safety 的 `TerminationToSafetyAlgorithm` 與 CEGAR 是分別控制的；BMC fixed-bound 也不經過 predicate 的 spurious counterexample 處理。

## 把 C 表達式轉成公式

- ASTConverter 會把 `x++` 降成看似沒有副作用的暫存變數。要在 CDT 原始 AST 檢查純度，並拒絕 pre／post side assignment。
- 沒宣告型別的 wrapper 遇到 `~` 時，結果可能殘留 `CProblemType`，要依整數提升補上型別。
- 型別照原始宣告：`unsigned char` 是 8 位元，不要因為只用到一個 bit 就改成 BV1；檔案層級的全域變數不加函式前綴。

## 其他

- 漏掉 `cpa.predicate.memoryAllocationsAlwaysSucceed=true` 時，malloc 可以回傳零，會產生假的反例，和官方結果對不上。
- non-interpolating solver 已證明 UNSAT 時，`fallbackWithoutInterpolation` 之後仍可能重拋原本的插值錯誤。INFO 訊息不足以證明 UNSAT。
- 輸出 ARG 的 DOT 時遇到 null root 的 NPE，可設 `cpa.arg.export=false`，並確認其他輸出不變。
