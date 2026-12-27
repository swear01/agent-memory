---
title: LLM agent 批次：`Request blocked` 是偶發拒絕、CLI 暗中重試、兩台映像 .Id 不同
scope: domains/llm-inference
status: active
updated: 2026-12-28
tags: [llm, agent, batch, retry, docker]
---

## 供應端偶發拒絕，看起來像內容被擋

- **症狀：** `Codex error: Request blocked.`，數百次請求中 2 次，每次都讓整批停掉。
- 先比對被拒的請求與過去成功的請求。同一題、同一提示、同樣的前文，一小時前成功、這次被拒，就能排除「內容必定觸發」。
- 在**請求層級**重試（例如 3 次、間隔 2/4/8 秒，計入時限），用盡才算基礎設施錯誤，並列入統計。
- agent CLI 可能讀主機的全域設定並自行重試（pi 的全域設定曾是 6 次），紀錄裡卻看不到。每次執行給它專用的設定，重試次數寫進結果，比較的兩邊必須相同。

## 其他

- 某個模型 73% 的工具呼叫報 `Resource temporarily unavailable`，其他模型幾乎沒有：容器行程上限 32 只打到會開子 agent、平行跑工具的模型。改成 4096 後不再發生。
- 兩台的映像內容相同，Docker 回報的 `.Id` 卻可能因儲存方式不同而不同。改比 config digest 和各層 RootFS。
- 批次設定檔若被每組記了雜湊，續跑時不能改它；續跑紀錄另存一檔。

一般規則見 [批次中斷後續跑](../../tools/experiments/interrupted-batch-resume.md)，工具卡住見 [docker exec 診斷](../../tools/docker/exec-unfinished-tool-calls.md)。
