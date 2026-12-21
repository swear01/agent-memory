---
title: Kahoot 自動作答的快速 LLM 模型與 API 參數
scope: tools/browser
status: active
created: 2026-12-22
updated: 2026-12-22
tags: [kahoot, llm, latency, playwright, anthropic, openai, groq]
---

# Kahoot 自動作答的快速 LLM 模型與 API 參數

以下為 2026-11 的量測結果，用於選模型與設定參數。

## Anthropic (`ANTHROPIC_API_KEY`)

- `claude-haiku-5-5`：預設開啟 thinking 約 **1.61 s**（暖機 HTTP/2 長連線後約 **0.59–0.81 s**）；thinking 共用 `max_tokens`，建議設 `max_tokens >= 4096` 避免 JSON 被截斷。設 `thinking: {"type": "disabled"}` + `temperature: 0` 約 **1.18 s**（開啟 thinking 時不可傳 `temperature`）。
- `claude-opus-5-5`：不支援 `thinking.type="disabled"`，須用 `thinking: {"type": "adaptive"}` + `output_config: {"effort": "low"}`，實測約 **1.09 s**。
- `claude-sonnet-5-5`：關閉 thinking 須用 `thinking: {"type": "between_tools"}`，實測約 **1.57 s**。
- 傳輸層：`api.anthropic.com` 未開放 HTTP/3（無 `alt-svc: h3`）；`api.groq.com` 雖有 `alt-svc: h3`，但 `httpx` HTTP/2 長連線暖機後已貼近 RTT + TTFT 下限。

## Groq (`GROQ_API_KEY`)

- `openai/gpt-oss-120b`（`reasoning_effort: "low"`，`response_format: {"type": "json_object"}`）：單題實測約 **0.65–0.77 s**（端到端 4 題平均 **657 ms**）。

## OpenAI (`gpt-6.2-sol` / `gpt-6.1-terra` / `gpt-6-luna` / `gpt-6.2-astra`)

- `gpt-6.2-sol` 支援 `reasoning_effort: low | medium | high | xhigh`（傳 `none` 回 HTTP 400）及 `image_url` Vision；單題實測約 **2.08–2.59 s**。
- Fast mode 需傳 `service_tier: "priority"`（`gpt-6.2-sol` 與 `gpt-6.1-terra` 皆實測回傳 `served_tier="fast"`，分別約 **1.63 s**／**1.08 s**）。若切換到不支援 `priority` 的模型回 HTTP 400 時，自動移除該欄位重試。
- 量測當時的線別（現行 Astra 為 `gpt-6.3-astra`，未量測）：`gpt-6-luna`（1.69 s）、`gpt-6.1-terra`（0.96–1.70 s）、`gpt-6.2-sol`、`gpt-6.2-astra`（2.36 s）。

## 本機 DeepSeek Gateway (`127.0.0.1:35001/v1`，marker key `local-gateway`)

- `deepseek-flash`（served `deepseek/deepseek-v4.1-flash`）支援 `reasoning_effort: "low"` 與 `response_format: {"type": "json_object"}`，單題實測約 **0.95 s**。因會輸出 `reasoning_content`，`max_tokens` 須設 `>= 2048`。
- 若用於 Brave MV3 擴充，API 呼叫須放進 `background.js`（避免頁面 Mixed Content / Brave Shields 攔截），且嚴禁頂層 `await`。
