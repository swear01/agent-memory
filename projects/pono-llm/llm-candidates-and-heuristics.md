---
title: "pono-llm LLM 候選、request 與 heuristic 規則"
scope: projects/pono-llm
status: active
created: 2026-09-16
updated: 2026-12-22
tags: [pono-llm, llm, candidates, heuristic, request]
---

# pono-llm LLM 候選、request 與 heuristic 規則

## 手造 eq 候選缺 wrapper，篩選器與去重器讀錯層，導致零注入

- 症狀：手造 eq 候選缺 predicate_ast wrapper，但合法 LLM 候選的 form 位於 wrapper 內。篩選器讀外層 form，去重也讀錯層，結果回報零注入。
- 沿候選的產生、解析、篩選、去重與下游消費核對同一 schema。
- 用實際候選結構驗證各段。不能把本地 wrapper 錯誤歸因為模型不會產生候選。
- 格式一致不代表候選不變式正確。
- 此修法未驗證：沒有修後注入或 soundness 驗證。

## Prompt 很短，request 仍可能很大

- 症狀：估算的 prompt 約千 token，但 API 回報的用量遠大於此。實際欄位清單顯示 property_desc 超過兩百萬字元，prompt builder 會讀入該欄位。
- 檢查實際序列化 request 的欄位與大小，不要只看 prompt 文字。
- 對不需要的上游大型內容採明確省略或有界摘要，並保留截斷狀態與語意限制。
- 此修法未驗證。

## LLM 建議刪 literal 或減少 CEGAR rounds，不能當正確性或提速保證

- 將 LLM 順序當 heuristic。保留完整 IC3 frame／初態與 solver admission。
- 少 literal 會擴大 cube，並加強否定 clause。reject 不能單獨解讀成可達。
- 配對量 solver 工作、各階段請求等待及總 wall time，避免 Stage 2 多次呼叫吞掉收益。
- fib 單例的 guided timeout 沒有分段量測，不能歸因到某一階段。
- literal drop 順序本身尚無 A/B 或實作證據。
