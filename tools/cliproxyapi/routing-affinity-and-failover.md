---
title: CLIProxyAPI 的 session affinity、備援沒觸發與換版陷阱
scope: tools/cliproxyapi
status: active
updated: 2026-12-28
tags: [cliproxyapi, gateway, failover, affinity, attribution, user-agent, openrouter, opencode, command-code]
---

適用於 v8.0.53 附近版本。

## 路由

- **帶了 session header，路由仍隨 prompt 變。** 同時送上游要的 `x-opencode-session` 和 CLIProxyAPI 自己的 `X-Session-ID`／`X-Session-Affinity`。沒有後者時，它會退回用內容 hash。Pi 可設 `compat.sendSessionAffinityHeaders=true`、`sessionAffinityFormat=openrouter`。
- **低優先的備援沒觸發。** 已建立的 affinity（或 prompt 前綴 hash）會蓋過 priority。用新 session 加新 prompt 測。
- **上游回 400 沒有換下一個。** 400 預設不 failover。要對特定訊息設 `request-scoped-errors` 的 `continue-and-cooldown`，例如 `insufficient credits`。
- **額度用盡的上游一直回來。** 冷卻約 60 秒後又進 round-robin。確定用完就從設定移除該 provider，watcher 會 reload。
- **429 不一定是帳號額度。** `model_concurrency_rate_limit_exceeded` 是上游共享併發池。不要對所有 429 套同一規則。
- 多台主機共用 auth 目錄時，`save-cooldown-status` 會讓一台的冷卻影響其他台。

## 上游認不出是哪個 agent（OpenRouter 顯示 Unknown）

openai-compatibility 不會轉送呼叫端的 header，只送 `headers` 列出的。值寫 `$Header-Name` 就從呼叫端複製，沒送則省略；`User-Agent` 沒設定時會自動沿用呼叫端的。

| 上游 | 辨識用的 header |
| --- | --- |
| OpenRouter | `HTTP-Referer`（必要）、`X-OpenRouter-Title`；`X-OpenRouter-App-Visibility: hidden` 不公開。不看 `User-Agent` |
| OpenCode Go | `User-Agent`、`x-opencode-client`；沒有 `x-opencode-session` 回 400 `MissingSessionID` |
| Command Code | 沒有 agent 標識。2026-12-23 起 GOAT／Pro／Max 必須有 session ID，否則回 400 `session_id_required` |

- Command Code 設 `"CommandCode-Session-Id": "$CPA-SESSION-ID"`：這是 CLIProxyAPI 內部的 session ID，呼叫端沒送也有，同一對話各輪相同。
- agent 也要自己送。Pi 只在 base URL 是 OpenRouter 時才自動送歸因 header；走 gateway 時寫在 `models.json` 的 provider `headers`，OpenCode 寫在 provider `options.headers`。
- 轉送 `User-Agent` 後，Python `urllib` 的預設值會被 Cloudflare 擋（403 `error code: 1010`）。先替這類腳本設自己的 `User-Agent`，再改 gateway。

## 設定與換版

- render 腳本若整份覆寫 yaml，先更新 checkout 並和備份比對，否則舊 template 會讓線上少一組 provider，而 watcher 立刻生效。
- 改設定後模型仍走舊路徑時，查實際在跑的 instance、port 和 binary；同一台可能有多個。環境變數裡的 key 要重啟程序才會換。
- **macOS 換 binary 後 checksum 相同卻 SIGKILL。** 不要原地覆寫。從核對過的 archive 建新 inode，再原子替換。

DeepSeek 的 effort 對應見 [reasoning effort](deepseek-reasoning-effort.md)。
私人細節：用 `qmd.sh --private` 搜尋「CLIProxyAPI 部署與上游」
