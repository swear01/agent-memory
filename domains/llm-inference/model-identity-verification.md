---
title: deepseek-v4-flash 能讀圖：gateway 把舊 model id 別名到新模型，用 prompt_tokens 判別
scope: domains/llm-inference
status: active
confidence: high
updated: 2026-12-28
tags: [model-alias, model-id, gateway, vision, prompt_tokens, verification]
---

`deepseek-v4-flash` 為相容而暫時 route 到多模態的 V4.1 Flash，canonical id 是 `deepseek-flash`。官方 changelog 明載舊 V4-Flash 是純文字模型（「the text model DeepSeek-V4-Flash ignores the multimodal elements」），所以能讀圖的 `deepseek-v4-flash` 已不是 V4-Flash。

實測（16x16 純色 PNG 或點陣數字圖，同一段 prompt）：純文字模型丟棄 image part，`usage.prompt_tokens` 明顯偏低。

| model id | prompt_tokens | 行為 |
| --- | --- | --- |
| 自架 gateway 的 `deepseek-v4-flash`（實際轉到 Command Code） | 235 | 正確讀出圖中數字 |
| Command Code `deepseek/deepseek-v4-flash` | 235 | 正確讀出 |
| Command Code `deepseek/deepseek-v4.1-flash` | 235 | 正確讀出 |
| Command Code `deepseek/deepseek-v4-flash-fast` | 18 | `I cannot see an image.` |

- 判讀以 token 數為主，讀字為輔：帶斜線的 `0` 會讓 vision 模型把 `740` 讀成 `749` 或 `743`，這是 OCR 誤差，不是路由證據。
- 同一條 gateway 路徑上，`content` 常為空字串，答案只落在 `reasoning_content`。
- 查 gateway log 的 `[Routing]` 與 `[Upstream Unreachable]` 行，以及 fallback endpoint 的 `upstream_model`：fallback 若寫死舊 id，主路徑換新模型後兩條路徑的行為會不一致。
