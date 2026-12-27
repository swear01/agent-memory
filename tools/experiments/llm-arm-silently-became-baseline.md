---
title: 說「加了 LLM 沒有效果」之前，先確認 LLM 那一組真的有拿到回答
scope: tools/experiments
status: active
updated: 2026-12-28
tags: [experiments, llm, quota, http-429, http-402, truncation, ablation]
---

程式把 LLM 失敗當成「略過這一輪」時，實驗組會默默變成對照組：照樣跑完、紀錄齊全、解題數和對照組一樣。這時很容易誤下「LLM 或 thinking 沒有幫助」的結論。

| 成因 | 看得到的線索 |
| --- | --- |
| 訂閱額度用完（HTTP 429） | LLM 回合數為 0，skip reason 是呼叫失敗 |
| 預付餘額用完（HTTP 402） | 前半有回答，後半沒有 |
| prompt 超過 context（HTTP 400） | 都是原始碼特別大的題目 |
| reasoning 吃光輸出上限 | HTTP 200，`finish_reason=length`，正文空白 |
| 對照組自己壞掉 | 對照組大量 crash，看起來像 LLM 多解了幾題 |

## 收割前先查

1. 每題記錄成功回合、供應端失敗、空白或截斷、注入數，和 verdict 分開。舊紀錄沒有這些欄位就寫「無資料」，不要寫 0。
2. 兩組都要過同一個 crash 檢查。
3. 只補跑失敗的題目時，核對 commit 與設定相同；換了端點要註明。

開跑前先估用量會不會超過額度視窗。請求次數與重播的算法見 [LLM 請求計數](llm-request-accounting-and-replay.md)。
