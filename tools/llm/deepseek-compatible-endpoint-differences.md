---
title: DeepSeek 相容端點的差異：reasoning 欄位、response_format 與雙層錯誤
scope: tools/llm
status: active
updated: 2026-12-28
tags: [deepseek, command-code, opencode-go, gateway, reasoning_content, response_format, sse]
---

## 各端點的差異

2026-08-16 用 curl 直接打各上游得到的結果，寫轉接層前先重測一次。

- **思考內容欄位**：官方 DeepSeek 和 OpenCode Go 用 `reasoning_content`；Command Code 用 `reasoning`，另有 `reasoning_details`，串流的 `delta` 裡也一樣。
- **錯誤格式**：官方是單層；Command Code 是雙層，`error.message` 裡又是一段 JSON 字串。
- **`response_format: json_schema`**：官方回 400。同一家供應商的兩把 key 表現可能不同：OpenCode Go 的一把回 400，另一把接受。
- OpenCode Go 的串流最後一筆可能是 `{"choices":[],"cost":"0"}`，不能假設每一筆都有 `choices[0]`。
- 逐行改寫 SSE 時，結尾要 flush `TextDecoder`，否則會丟掉殘留的多位元組字元。解析失敗的行原樣放行。
- 上游已回應、只是讀 body 失敗時，直接回 502，不要自動重試，否則可能重複計費。

effort 的對應見 [CLIProxyAPI 與 reasoning effort](../cliproxyapi/deepseek-reasoning-effort.md)。
