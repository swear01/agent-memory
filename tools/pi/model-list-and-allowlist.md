---
title: "Pi 的模型清單：哪個設定才真的擋模型，怎麼驗證"
scope: tools/pi
status: active
updated: 2026-12-28
tags: [pi, models, allowlist, enabledModels, list-models, deepseek, gateway]
---

# Pi 的模型清單：哪個設定才真的擋模型，怎麼驗證

以 Pi 1.10.0 為準。改模型 ID 時只換指定的那個，其他模型、provider、預設值保持不動。

- `~/.pi/agent/settings.json` 的 `enabledModels`、`defaultProvider`／`defaultModel` 只控制預設與循環選擇，擋不住其他模型。1.10.0 已不載入 `pi-model-filter`，`model-filter.json` 不再起作用。
- 要真的限制，得用 extension 在 session 內擋。隔離測試：只有 `enabledModels` 或加上 `pi-model-filter` 時，RPC 會列出清單內外的模型；載入 allowlist extension 後只剩清單內的。
- 自訂 provider 的新 ID 必須出現在 `models.json` 的 `providers["<provider>"].models`。內建 provider 的舊 catalog 可能來自 `models-store.json`。

## `pi --list-models` 不能當證據

- 它直接讀 `ModelRuntime`，不跑 extension 的 `session_start`，會繞過 allowlist；也不列 OAuth provider（例如 openai-codex）。`pi` 本身若是 wrapper 或 alias，輸出還可能被再過濾，先用 `command -v pi` 查實際入口。
- 在 session 內讀 `ctx.modelRegistry.getAll()/getAvailable()`，或用 `--mode rpc --no-session` 送 `{"id":"1","type":"get_available_models"}`。
- 最後以實際呼叫為準：允許的模型 `pi -p --no-tools --model <provider>/<id>:low "Reply with exactly: ok" </dev/null` 回 `ok`，移除的要報錯。透過 ssh 跑時一定要接 `</dev/null`，否則 pi 會吃掉後續腳本的 stdin。

## 改名之後

- 已啟動的 session 持有 model 物件，可以續跑；resume 時若找不到舊 ID，可能改用 `currentModel`、預設或第一個可用模型。改名期間在 gateway 保留舊別名。

## 回覆是空的，`finish_reason=length`

DeepSeek 請求即使同時設 `reasoning_effort=none` 與 `thinking.type=disabled`，有些 upstream 仍把輸出額度全花在推理。`usage.completion_tokens` 等於 `reasoning_tokens` 就是這種情況。

私人細節：用 qmd.sh --private 搜尋「Pi 模型白名單 遷移」
