---
title: CPAchecker 跑 SV-COMP 題組：設定、選題與 portfolio 比較的陷阱
scope: tools/cpachecker
status: active
updated: 2026-12-28
tags: [cpachecker, sv-comp, portfolio, interpolation, benchmark]
---

## 設定

- `svcomp26` 在 `config/unmaintained/svcomp26.properties`，自帶 reachability spec，不要再加 `--spec default.spc`。包裝腳本若寫 `${SPEC:-default.spc}`，傳空字串也會回退預設；想用空值關掉要寫 `${SPEC-default.spc}`。
- 它的 portfolio 內部會平行跑分析，外層並行數要壓低。
- 命令列用 `--option`，舊的 `-setprop` 會被拒絕。
- 插值預設是 `SEQ_CPACHECKER` 加 `ZIGZAG`。同一題 ZIGZAG 約 1.3 秒解出，`FORWARDS` 到 150 秒仍 UNKNOWN。自訂多策略時把 ZIGZAG 當預設。

## 選題

- 幾秒內就 UNKNOWN 的題多半是插值不支援，不是收斂慢。log 常見 `splitting of AB-mixed terms not supported`、`uncolorable Array proof`、`can't build ie-local interpolant`、`eager fp solver does not support proof generation`。評估 refinement 策略時排除。
- `memmove ... handling is disabled` 可開 `cpa.predicate.enableMemoryAssignmentFunctions=true`，但會警告展開上限 20、可能失去 soundness。要用就兩組都開並註記。

## 比較 portfolio

- 增減題數要看是哪個子分析給出 verdict。log 的 `<config>.properties finished successfully.` 可當線索。
- 相同設定重跑就可能恢復一半「少解」的題，所以差距可能只是資源競爭。重跑只用來診斷，不能計入單次執行的成績。

結果彙整見 [批次 log 判讀](batch-log-verdicts.md)。
