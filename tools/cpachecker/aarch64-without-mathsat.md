---
title: CPAchecker 在 Linux aarch64：沒有 MathSAT 時的 solver 選擇與限制
scope: tools/cpachecker
status: active
updated: 2026-12-28
tags: [cpachecker, aarch64, mathsat, princess, smtinterpol, interpolation]
---

環境：CPAchecker 4.2.2、OpenJDK 21、Linux aarch64（2026-04）。

**結論：要重現論文數字或跑大量 predicate／插值分析，直接用 x86_64 機器。** aarch64 上能做到工具正常結束，但測試題在 300 秒內只得到 `UNKNOWN`。

症狀：官方 zip 或論文 artifact 每題幾秒就失敗，log 停在 `Parsing CFA...` 附近。預設 solver 是 MathSAT5，附帶的 native 檔只有 x86_64。用 `ant` 從原始碼編譯會成功，`--version` 也正常，但仍沒有 aarch64 的 MathSAT；要實跑一題 predicate analysis 才算數。

## 換成純 Java solver

| 設定 | 結果 |
|---|---|
| `solver.solver=SMTINTERPOL` | 不支援 bitvector 與 float，沿用預設編碼會失敗 |
| 加 `cpa.predicate.encodeBitvectorAs=INTEGER`、`encodeFloatAs=INTEGER` | 能啟動，但卡在 `Interpolator`，300 秒沒有 `Verification result` |
| `solver.solver=PRINCESS`，預設 stack | `Refinement failed … Princess ran out of stack` |
| `PRINCESS` 加 `-stack 128m` | 300 秒正常結束，得到 `UNKNOWN, incomplete analysis` |

INTEGER 編碼只是近似，不能和 MathSAT 的 bitvector 結果直接比較。

## 把舊 artifact 的設定搬到 4.2.2

由讀原始碼得出，沒有做對照實驗：

- 4.2.2 沒有 `cfa.transformIntoSingleLoop`，傳入會變成 `Invalid configuration`。
- artifact 靠它把程式轉成單一迴圈，再配 `dar.fallBack=false`、`imc.fallBack=false`。少了轉換又關閉 fallback，遇到多迴圈就丟 `Multi-loop programs are not supported`。
- 拿掉 `fallBack=false` 可以跑，但會退回 BMC，量到的已經不是原本的 DAR／IMC，不能寫成重現論文。

相關：[建置與 native crash](build-and-native-solver-crashes.md)
