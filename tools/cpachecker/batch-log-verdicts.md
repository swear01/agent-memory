---
title: CPAchecker 批次結果：log 沒有 verdict（forcing immediate termination）與固定名稱 crash
scope: tools/cpachecker
status: active
updated: 2026-12-28
tags: [cpachecker, mathsat, timeout, benchmark]
---

## log 沒有 `Verification result:`

- 症狀：尾端是 `Shutdown was requested but CPAchecker is still running after 10s, forcing immediate termination now`，stack 停在 `Mathsat5NativeApi.msat_all_sat` 或插值。
- 原因：時間上限到了，但執行緒卡在 MathSAT native 呼叫，10 秒後 `ForceTerminationOnShutdown` 強制結束，來不及印結果。對照組也會有，不能直接算成新方法造成的。
- 把外層 `timeout` 的寬限加長，預期救不了：程序是自己強制結束的（依 log 推論，未做對照）。
- `cpa.predicate.refinement.timelimit` 只管插值，管不到 boolean abstraction 的 `allSat`，還會改變 refinement 行為；加了就要兩組一起重跑。
- 做法：runner 結束後補記為 UNKNOWN 並註明中止原因。exception 另記 ERROR。

## 批次寫 Done，其實只跑了一半

約一半的題目是 `SKIP (missing)`，腳本仍正常結束；當時 benchmark 目錄在批次進行中被改名，很可能就是原因。

## `Identifier 'false' can not be used, because it is a keyword of SMT-LIB2`

`loops-crafted-1/watermelon.c` 宣告了名為 `true`、`false` 的全域變數。refinement 把插值的 atom 還原成原始變數名時丟出 `IllegalArgumentException`，整個分析中止。記成工具錯誤，不算方法失敗。
