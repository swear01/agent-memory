---
title: LLM 提 lemma 幫 IC3：位寬溢位、單一 query 吃掉預算與最後檢查逾時
scope: domains/verification
status: active
updated: 2026-12-28
tags: [formal, ic3, llm, lemma, invariant, houdini, btor2]
---

比較方法見 [和傳統 solver 比較](llm-prover-vs-solver-evaluation.md)。

- **位寬溢位。** 模型常寫 `head + 6'd17`，但 pointer 只有 6 bit，結果 wrap。這種錯要幾十步才出現，淺的 BMC 抓不到。加靜態位寬檢查，並把「需要幾 bit」回給模型。
- **一條 lemma 吃掉全部預算。** 已接受的 lemma 也可能讓單一 query 慢上千倍。記錄每個 query 的時間並設單次上限；超時就拿掉最近一批 lemma 重問，並記住拿掉過哪些。
- **只修一處，時間會搬家。** 兩個階段都會重查同一批難 lemma 時，兩處要一起修。
- **不要太早停。** 「連續 K 次沒有接受新 lemma 就停」會砍掉後來能證出的 run。先用舊紀錄回放，看會誤砍幾個。

## 已找到完整 invariant，最後的 consecution 檢查卻逾時

- 逐條查 `Inv ∧ T ∧ ¬lᵢ′`（不要放同一個查詢）可以快上數百倍。有界 `forall` 也要展開後逐條檢查。
- 反覆檢查累積的候選時，上次已證明歸納的那一組必定是 UNSAT，直接跳過。
- 「有 invariant 但逾時」先看時間花在搜尋還是最後驗證。後者是檢查寫法的問題，不能算成演算法解不出，修好它也不是方法上的改進。

私人細節：用 `qmd.sh --private` 搜尋「LLM lemma IC3 kernel」。
