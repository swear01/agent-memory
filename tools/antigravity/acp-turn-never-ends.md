---
title: agy 在 ACP 模式答完後一直顯示思考中
scope: tools/antigravity
status: active
updated: 2026-12-28
tags: [antigravity, agy, acp, hapi, watchdog]
---

症狀：回答已經完整出現，client 卻好幾小時都顯示 thinking。agy 程序還活著，也會回應其他 RPC。

原因：agy 串流完最終回答後沒有回覆 `session/prompt`，client 等不到 `stopReason`。這是 agy 的問題，2026-12-13 查時未修。上游回報的觸發情況：

- 後端串流沒有正常收尾，常伴隨暫時性的 `EOF` 或 `503`：[#1916](https://github.com/google-antigravity/antigravity-cli/issues/1916)、[#1041](https://github.com/google-antigravity/antigravity-cli/issues/1041)。
- 1.5.15 起，背景工作或子 agent 沒結束時，prompt 會一直開著：[#1899](https://github.com/google-antigravity/antigravity-cli/issues/1899)。

## 處理

1. 先按 Stop；agy 可能不理 `session/cancel`，這時結束該 session 的 agy 程序，再恢復同一個對話。
2. 被取消的那輪回答可能沒寫進 agy 自己的紀錄（#1916），下一輪要重貼重點。

## 在 client 加看門狗時的條件

HAPI 的做法在 [tiann/hapi#2929](https://github.com/tiann/hapi/pull/2929)（2026-12-13 時未合併，只用模擬 backend 測過）。為了不誤殺還在工作的 agy，全部成立才收尾：

- 60 秒沒有收到任何 ACP 通知，包括不顯示內容的通知。
- agy 的 transcript 裡有這次 prompt 自己的 `USER_INPUT`，而且最後一步是 `DONE`、沒有工具呼叫。否則背景喚醒寫下的回答會被當成新 prompt 的答案。
- 整個對話沒有 `RUNNING` 的步驟，也沒用過 subagent、swarm、schedule、workflow。只看本輪會殺掉前幾輪留下的工作。
- 讀 transcript 出錯時跳過這次檢查，不能讓 session 崩潰。

代價是漏抓：用過背景工具的對話仍要手動 Stop。

登入失效造成的「完全沒有輸出」是另一件事，見 [HAPI × agy](hapi-agy-integration-status.md)。
