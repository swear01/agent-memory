---
title: Reasoning 模型在 OpenAI 相容介面下的 max_tokens 與空字串截斷
scope: tools/llm
status: active
updated: 2026-12-22
tags: [llm, reasoning, deepseek, token-budget, openai-compat]
---

# Reasoning 模型在 OpenAI 相容介面下的 max_tokens 與空字串截斷

呼叫有思考鏈（Reasoning）的模型（例如 `deepseek-flash`、`deepseek-pro`，或 DeepSeek V3/R1 相容架構）做簡短文字任務（分類代碼標籤、簡短主題命名）時，若 `max_tokens` 設成預期輸出長度（例如 `30` 或 `40`），會拿到空字串。URL 例如本地 Gateway `127.0.0.1:35001/v1/chat/completions`。

## 症狀與判讀

- `choices[0].message.content` 回傳空字串 `""`，看起來像模型拒答或輸出丟失。
- 實際上是思考 token 先耗盡整個 `max_tokens` 預算，`finish_reason: "length"` 提前中斷。
- 判讀時先檢查 `finish_reason` 是否為 `"length"`，以及 `usage.completion_tokens_details.reasoning_tokens`。
- 保存原始結構化回應，把截斷與 JSON 解析錯誤、模型正常回傳零候選分開。

## 處置

1. 思考鏈模型的 `max_tokens`（或 `max_completion_tokens`）即使預期內容只有 2～5 個字（如類別名稱），也先以 `500` 到 `1000` 測試。實際下限依 provider、模型與回應而定。
2. 若任務是高吞吐、確定性高的純文字提取或代碼標記，且不需要推理，在 Gateway 設定或請求參數關閉 reasoning，或改用非 reasoning 的 direct-completion 模型。
