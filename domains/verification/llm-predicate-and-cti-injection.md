---
title: 把 LLM 候選接進 CEGAR／IC3：整批跑完 LLM 卻沒參與、predicate 注入與過大的 CTI prompt
scope: domains/verification
status: active
updated: 2026-12-28
tags: [llm, cegar, ic3, predicate, sidecar, cti, prompt]
---

## 非同步產生候選，LLM 卻從沒參與

- 症狀：題目全數解出，refinement 次數和 baseline 完全相同，看似「安全無退步」。實際上每題只記到「開始初始化」：daemon thread 在 JVM 結束時被殺掉，成功或失敗都沒留下紀錄。
- 每題記錄 LLM 狀態（成功、失敗、逾時、空回應、開始後無結果）、候選數與錯誤。只有「成功」的題目算有效的 LLM 實驗，靠 fallback 解出不算。
- 另設「先等第一批候選」的選項。外層逾時要加上這段等待。
- **退回策略要真的是原廠預設。** 一次大量退步的主因，是清單第一個標成預設、實際建的卻是別的策略；候選為空或同分時就選到它。低信心時也要退回預設。逐輪記錄選中的策略、分數與是否 fallback。

## 注入成功不等於進了 frame

在 solver reset 時 assert lemma、加入新 predicate、把 clause 加進 frame，是三種不同的整合。記錄走哪一種，並列出真正注入的條數；格式不支援或變數查不到時若默默跳過，「驗證過 N 條」會被誤寫成「注入 N 條」。

## Predicate 要不要先過「路徑蘊含」檢查

- `block ∧ ¬pred` 為 UNSAT，只說明 pred 在這條假反例的這一段成立。它不是在驗 Craig 插值，也不是正確性的必要條件；沒被蘊含的 predicate 仍可加進抽象精度。
- 精度加太多，會讓原本不到 1 秒找到的反例變成逾時（卡在 boolean abstraction 的 `allSat`）。退步的題逐題看。

## 反例太多，不要全塞進 prompt（IC3 類）

- 可行的折衷：literal 出現頻率加少數代表 cube，每輪只要一條 blocking clause。啟用條件看序列化後的大小，不看 CTI 個數。
- 這只解決傳輸和速度。候選仍可能全被拒絕，最多的原因是和初始狀態相交，其次是不歸納。管線正常與候選有用要分開驗收。
- literal 的極性要獨立存。從值推回極性時，`!(x=1)` 會被寫成 `x=1`。

證明是否成立見 [LLM 輔助模型檢查](llm-guided-model-checking-pitfalls.md)。
