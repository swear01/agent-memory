---
title: "LLM 呼叫太慢：prompt cache keepalive 與各家低延遲參數（2026-11 量測）"
scope: tools/llm
status: active
updated: 2026-12-28
---

## Anthropic prompt cache：兩次呼叫之間要跑很久的工具時

- 5 分鐘 TTL 的寫入是 1.25 倍，1 小時是 2 倍。間隔偶爾超過 5 分鐘時，不必改用 1 小時：接近 4.5 分鐘就送一次相同 prefix、`max_tokens: 0` 的請求來續期。實測（Opus 5.5，2026-11）271 秒時送出 keepalive，422 秒時 cache 仍可讀，花費極小。
- 中途截短對話歷史會讓 cache 失效，反而更貴。只增不改。
- 限制只輸出 JSON 或壓低 `max_tokens`，只省 1–2%，不值得優先做。

以下是單次短題的實測值，會隨版本與線路改變。

## Anthropic
- `claude-haiku-5-5`：預設開 thinking 約 1.61 s（暖機 HTTP/2 長連線後 0.59–0.81 s）；thinking 共用 `max_tokens`，設 `>= 4096` 避免 JSON 截斷。`thinking: {"type": "disabled"}` + `temperature: 0` 約 1.18 s（開 thinking 時不可傳 `temperature`）。
- `claude-opus-5-5`：不支援 `disabled`，用 `thinking: {"type": "adaptive"}` + `output_config: {"effort": "low"}`，約 1.09 s。
- `claude-sonnet-5-5`：關 thinking 用 `thinking: {"type": "between_tools"}`，約 1.57 s。
- `api.anthropic.com` 未開放 HTTP/3。

## Groq
- `openai/gpt-oss-120b`（`reasoning_effort: "low"`、JSON object）：0.65–0.77 s。HTTP/2 長連線暖機後已近 RTT + TTFT 下限。

## OpenAI
- `gpt-6.2-sol`：`reasoning_effort` 收 low–xhigh，傳 `none` 回 400；含 vision 單題 2.08–2.59 s。
- `service_tier: "priority"`：`gpt-6.2-sol` 約 1.63 s、`gpt-6.1-terra` 約 1.08 s（回傳 `served_tier="fast"`）。不支援的模型回 400 時移除欄位重試。

## DeepSeek
- `deepseek-flash`（`reasoning_effort: "low"`、JSON object）約 0.95 s；會輸出 `reasoning_content`，`max_tokens >= 2048`。
- 官方 API 只要短 JSON 卻等 100 秒（2026-06，`deepseek-v4-pro`）：模型預設會推理，省略 `reasoning_effort` 不等於關閉，`"none"` 當時回 400。要送 `thinking: {"type": "disabled"}`（OpenAI Python SDK 放在 `extra_body`），從 94–218 秒降到約 4.5 秒。經過 gateway 時行為不同，見 [reasoning effort](../cliproxyapi/deepseek-reasoning-effort.md)。