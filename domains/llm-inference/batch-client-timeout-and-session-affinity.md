---
title: 批次 LLM job 逾時、重試也逾時：CLIProxyAPI session affinity 與不冷卻的上游
scope: domains/llm-inference
status: active
updated: 2026-12-28
tags: [llm, gateway, timeout, streaming, cliproxyapi, session-affinity, github-actions]
---

情境：排程 job 經 CLIProxyAPI 呼叫模型，偶爾逾時，gateway 記 499。

- 供應商歸因要用 `X-Cpa-Trace-Id` 對到 gateway log 的 session-affinity 那一行。
- session affinity 會把同一個 job 的每次呼叫固定到同一個上游，那個上游慢，整個 job 都慢。
- 冷卻只由上游的錯誤觸發。**不回任何位元組也不報錯的上游永遠不會冷卻**，會一直留在輪替中。
- 額度用完的上游回 400 後短暫冷卻，之後又回到輪替，接手的備援可能更慢。
- 做法：只重試逾時的那一次推論，最多一次，且在任何副作用之前。重試時在 affinity header 換新的 UUID，成功後沿用新 session。不要在發布後重跑整個 job，會重複送出。
- `stream: false` 時 gateway 可能緩衝到生成完才回第一個位元組。同一長 prompt 實測：非串流首位元組 25.3 秒，串流 5.7 秒。

私人細節：用 `qmd.sh --private` 搜尋「排程 job 設計決定」。
