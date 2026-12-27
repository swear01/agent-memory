---
title: CLIProxyAPI 會改寫 DeepSeek 的 reasoning_effort；max_tokens 原樣轉送
scope: tools/cliproxyapi
status: active
updated: 2026-12-28
tags: [cliproxyapi, deepseek, reasoning-effort, thinking, max-tokens]
---

在 v8.0.53 和 v8.1.31 實測，兩版行為相同。

## effort 指定無效或回 400

openai-compatibility 的 model 沒寫 `thinking` 時，只認 `low/medium/high`：`none` 改成 `low`，`xhigh`／`max` 改成 `high`，`off` 回 400（`level "off" not supported`）。

- 設 `thinking: {levels: [off, low, medium, high, xhigh, max]}`，六個值就會原樣送上游。`medium` 和 `xhigh` 也要列，沒列的值會回 400。`minimal` 回 400。
- 加 `zero-allowed: true` 會讓 `none` 原樣送出，不收 `none` 的上游就回 400。
- 關推理要送 `reasoning_effort: off`。若設定的 `requests.payload.default` 會補 `reasoning_effort`，只送 `thinking: {type: disabled}` 關不掉。

## 各上游接受的值（2026-12）

| 上游 | 接受 |
| --- | --- |
| Command Code | `off/low/medium/high/xhigh/max`；`none` 回 400 |
| OpenCode Go | `none` 和 `off` 都收 |
| OpenRouter | `none/low/medium/high/xhigh/max`；`off` 回 400 |

gateway 不會把 `off` 轉成 `none`，所以備援到 OpenRouter 時 `off` 會回 400。

## v4.1 Flash 實際只有四檔

off < low < high < max。`medium`、`xhigh` 和不送都等於 high，和 DeepSeek 官方 thinking_mode 文件一致。同一題的推理 token：low 約 7–9k，high 約 9–13k，max 約 17–19k。

## 測試時的假象

- Command Code 非 streaming 的推理停在 32768，`finish_reason=stop`；streaming 不會。探測 effort 一律用 streaming。
- `max_tokens` 沒有 32767 上限，gateway 原樣轉送。v4-pro 收 393216，400000 被拒。`/v1/models` 顯示的 64000 只是沒設上限時的預設回報。
- Python urllib 預設的 User-Agent 會被 Cloudflare 擋，回 403 `error code: 1010`。換一個 User-Agent。
- 要知道 gateway 改了什麼：複製設定、只留一個 provider，把 `base-url` 指向本機 echo server，看上游實際收到的 body。不要從 round-robin 的線上 instance 推斷。

私人細節：用 `qmd.sh --private` 搜尋「CLIProxyAPI 部署與上游」
