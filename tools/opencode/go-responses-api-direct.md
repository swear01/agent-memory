---
title: 直接呼叫 OpenCode Go API：Insufficient balance、model_not_allowed、MissingSessionID、週額度、CORS 與 DeepSeek 網頁搜尋
scope: tools/opencode
status: active
updated: 2026-12-28
tags: [opencode-go, opencode-zen, gpt-6-luna, responses-api, cloudflare, rate-limit, deepseek, web-search, dsh]
---

2026-08 與 2026-10 實測。Gateway 該怎麼分類這些錯誤，見 [備援沒觸發](../llm/gateway-quota-failover.md)。

## 錯誤對照

| 症狀 | 原因與做法 |
|---|---|
| 有 Go 訂閱卻回 `CreditsError: Insufficient balance` | 打到 `https://opencode.ai/zen/v1`，扣的是 Zen 預付餘額。改用 `https://opencode.ai/zen/go/v1`；同一把 key 兩邊都能通過認證 |
| `gpt-6-luna` 在清單裡，呼叫卻回 `model_not_allowed` 或 `ModelProtocolUnsupported` | 不相容 chat completions，改用 `POST …/zen/go/v1/responses` |
| 400 `MissingSessionID` | 缺 `x-opencode-session` |
| 429 `GoUsageLimitError`，`metadata.limitName: weekly` | 除了 5 小時滾動額度還有週額度。依 `Retry-After`（可長達數天）停下並回報，固定間隔重試沒有意義 |
| 401（打 `api.deepseek.com`） | Go 的 key 不能用在官方 DeepSeek |
| curl 能通，瀏覽器前端不行（2026-12-13） | `OPTIONS` 回 404、沒有 CORS header，preflight 就被擋。要經自己的伺服器或原生 App |

`/responses` 用 `instructions` 放 system prompt、`input` 放使用者內容。回應會回顯 `reasoning.effort`，並有 `usage.output_tokens_details.reasoning_tokens`。log 不要含 `Authorization`。

## DeepSeek 伺服器端搜尋只有 Anthropic 格式能用

| 請求 | 結果 |
|---|---|
| `POST /search` | 404 |
| `/chat/completions` 加 `search_options` | 被忽略，沒有搜尋，也不報錯 |
| `/chat/completions` 加 `tools: [{type: web_search}]` | `unknown variant web_search` |
| `/messages` 加 `web_search_20250305` 工具 | 可用；只認 `x-api-key`，只送 Bearer 會被擋 |

看 `usage.server_tool_use.web_search_requests` 確認真的有搜尋，不要只看模型的回答。

## DeepSeek Harness（`dsh` 0.1.0-rc.6）改走 Go

對話和搜尋是兩個區段，只改第一個時，搜尋仍會用 `DEEPSEEK_API_KEY` 直連官方並另外計費：

```yaml
# ~/.dsh/settings.yaml
llm-deepseek:
  baseURL: https://opencode.ai/zen/go/v1
  apiKeyEnv: OPENCODE_API_KEY
web-search-deepseek:
  baseURL: https://opencode.ai/zen/go/v1
  apiKeyEnv: OPENCODE_API_KEY
```

key 放在 `~/.dsh/.credentials.yaml`（0600），環境變數優先於它。這是早期預覽版的設定，新版先核對欄位名。
