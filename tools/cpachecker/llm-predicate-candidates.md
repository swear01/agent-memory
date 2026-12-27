---
title: 讓 LLM 給 CPAchecker 提 predicate：陣列語法、位寬衝突與超大原始碼
scope: tools/cpachecker
status: active
updated: 2026-12-28
tags: [cpachecker, llm, predicate-abstraction, cegar, smt, prompt]
---

## 陣列候選大量被拒，不是模型不會

- 症狀：被拒的候選多數含 `a[i]`。模型其實寫得出 `c[i] == i*i*i` 這類有用的式子。
- 原因：CPAchecker 把元素讀取編成類似 `(select *heap@N (bvadd addr@N (bvshl i 3)))` 的式子，模型只看得到原始碼的變數名，寫不出 heap 符號、位址與 SSA 版本。
- 做法：讓模型寫 C 語法 `a[i]`，由確定性的程式翻譯。不要從頭拼公式：從 trace 找出既有的存取式，去掉版本當模板，換上候選的索引，再用目標位置的 SSAMap 套回版本。
- 翻譯時要顧到：索引整數提升的 sign／zero extension、元素寬度和索引寬度不同、dump 裡 `|name|` 的直線只是輸出語法、模型偶爾寫出的 `N@2` 版本號要剝掉。

## `A symbol with name 'SIZE@3' already exists, with type: T(21)`

MathSAT 在同一 context 看到同名但不同位寬的符號。例子是 `short SIZE`：block formula 用 16 位元宣告，候選的 parser 用 32 位元宣告。解析候選時先沿用該位置 block formula 已宣告的變數與寬度，不合就拒絕。純量和陣列兩條路徑都要測，只修一條仍會 crash。

## 原始碼超過 context

- SV-COMP 的 eca 家族單檔 2.8–6.3 MB，直接放進 prompt 會超過一百萬 tokens（HTTP 400）。btor2c 與 neural-networks 也有 1–3 MB 的檔案。
- eca 幾乎是一個巨大函式，按函式切沒有用。只留反例路徑經過的行、loop head、頂層宣告與所有 assertion 位置，6.31 MB 可以降到約 29 KB。
- 容易切錯的地方：在原始碼前加檔名標頭會讓行號位移，多檔時用各檔自己的行號；全域陣列只留宣告，不留初始化；`extern void __VERIFIER_assert(int);` 是宣告，不是 assertion，有些題目只有 `reach_error()`。

predicate 有沒有真的生效見 [predicate analysis](predicate-analysis-pitfalls.md)，流程面見 [LLM 候選注入](../../domains/verification/llm-predicate-and-cti-injection.md)。
