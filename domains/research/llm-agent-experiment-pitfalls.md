---
title: 比較 LLM agent 的解題實驗：常見的錯誤結論
scope: domains/research
status: active
updated: 2026-12-28
tags: [llm, agent, evaluation, statistics, benchmark]
---

- **先查新功能有沒有觸發。** 看 log 確認那個功能在解出的 run 真的動作過，才能歸功於它。
- **Prompt 可能已經洩漏答案。** 「模型自己找到關鍵拆法」的結論，後來發現 prompt 有一句提示，拿掉後比例明顯下降。宣稱模型自己發現某事前，先跑無提示版。
- **選單順序有偏差。** 平手常取第一項。有一條規則給正確和錯誤的候選打同分，靠排序選對；順序反過來就幾乎全錯。正反兩種順序都要測。
- **離線回放的限制。** 重播錄下的 LLM 回覆只能比較程式本身的時間。改動讓請求內容和原紀錄分岔後，不能用來估解出率。

LLM 那組其實沒拿到回答的情形見 [實驗組默默變成對照組](../../tools/experiments/llm-arm-silently-became-baseline.md)。環境造成的偏差見 [比較 LLM 解題環境](../llm-inference/comparing-agent-environments.md)。
