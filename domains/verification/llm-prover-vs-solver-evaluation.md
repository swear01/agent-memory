---
title: 比較 LLM 輔助證明器和傳統 solver 時，容易讓結論站不住的地方
scope: domains/verification
status: active
updated: 2026-12-28
tags: [llm, model-checking, ic3, benchmark, baseline, portfolio, par-2]
---

以下都是實際被審查抓到的問題。

## 對照組

- **「LLM 的 lemma 交給 solver」要和聯集比。** 對照是「兩邊各自跑、取聯集」，不是 solver 單獨跑；差距可能只剩幾題。
- **接力流程的時間要算完整。** lemma 要先跑完 agent 才拿得到。另分開報「候選已固定時的證明時間」。
- **solver 解不出，先查是逾時還是記憶體用完。** portfolio 的十幾個 worker 擠在一顆核心或一個記憶體上限裡時，對照會偏弱。
- **宣稱「只有 LLM 解得出」前，看模板 baseline 真的注入了什麼。** 候選若依「單變數 → 兩變數 → affine」產生又設總上限，第一個變數就會用完名額，後面的模板一個都沒注入。替各家族分配額，並加一個便宜的排序 baseline；補成對等後，獨有解可能消失。看過結果才加的 baseline 要標成事後反證。
- 篩題用的短時限不能和正式時限混著說「解不出」。

## 題目

- **held-out 要回頭查開發時的 run 目錄。** 同一家族只是尺寸較小，也算用過。
- 改名、混淆的變體若已證明等價，題數用不重複的算。
- 符合條件的題數為零，記成 not-run，不是失敗。

## 指標與紀錄

- 多解了題的那組，在雙方都解出的題上可能反而較慢。共同解出題的時間要另外報。
- **快慢分類不穩定。** 重跑同一份資料，verdict 可以全部一致，「有沒有比 baseline 快」卻有一部分翻轉，翻轉的比值多在 1.0 附近。設雜訊帶並重跑多次。
- 主檢定以題目為單位。唯一一次的 solver run 不能配給多個 agent run。5 比 0 的配對檢定 p 約 0.06，還不顯著。
- **沒跑過和解不出要分開。** 統計前先看每筆 run 的 agent 種類欄位，不要只看題名和 verdict。
- ASan 版 solver 和虛擬記憶體上限不相容，LeakSanitizer 也會改掉 exit code。正式實驗用 release build。

一般 agent 實驗的統計見 [比較 LLM agent 的解題實驗](../research/llm-agent-experiment-pitfalls.md)。候選與證明本身的陷阱見 [LLM 輔助模型檢查](llm-guided-model-checking-pitfalls.md)。
