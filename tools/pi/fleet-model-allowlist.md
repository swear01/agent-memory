---
title: Pi model allowlist 在 fleet 每台要改三處
scope: tool
tool: Pi coding agent
tags: [pi, fleet, models, allowlist]
status: active
created: 2026-12-13
updated: 2026-12-21
---

# Pi model allowlist 在 fleet 每台要改三處

Pi 的可用模型在每個 home 的 `~/.pi/agent/` 由三處共同決定，只改一處不會生效：

1. `settings.json` 的 `enabledModels`、`defaultProvider`/`defaultModel`
2. `model-filter.json` 的 provider rules
3. `extensions/strict-model-allowlist.ts` 的 `allowed` Set（真正擋模型的地方；runtime 對非清單模型報 `not found` 或 `blocked by strict-model-allowlist`）

自訂 provider（例如舊的 `valkyrie-ninfer`、`meta` modelOverrides）另外在 `models.json`。

Fleet homes：Mac、mazu（athena 共用）、cthulhu（valkyrie 共用）、su_zeus、oracle、swop（Windows，`ssh -o HostName=100.69.9.16 swop`，公網 IP 常 timeout）。Python 腳本用 `ssh host python3 - < script` 推送，swop 用 `python -`。

驗證：`pi --list-models` 不列 OAuth provider（openai-codex 不會出現），也繞過 allowlist（swop 會列出全部），不能當證據。要用實際呼叫：允許的模型 `pi -p --no-tools --model openai-codex/<id>:low "Reply with exactly: ok" </dev/null` 回 `ok`，移除的模型要報錯。透過 ssh 跑時 stdin 要接 `</dev/null`，否則 pi 會吃掉後續腳本。

2026-12-13 狀態：GPT 改為 `gpt-6.3-astra`、`gpt-6.2-sol`、`gpt-6.1-terra`、`gpt-6-luna`（與 Codex allowlist 相同），保留 `gpt-daybreak-blue-latest`，移除 muse 與 ninfer，預設改為 `openai-codex/gpt-6.2-sol`。各機 codex OAuth refresh token 各自獨立。

2026-12-21：四個 home（Mac、mazu NFS、zeus 的 swear02、oracle）預設改為 `openai-codex/gpt-6.3-astra`。極簡 prompt 由 `extensions/minimal-harness.ts` 只套用在 Astra／Sol，DeepSeek 等其他模型保留 Pi 原廠 prompt。swop 離線未改。
