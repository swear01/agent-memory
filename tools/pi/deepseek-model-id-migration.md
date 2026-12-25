---
title: Pi fleet 的 DeepSeek model ID 遷移與模型白名單
scope: tools/pi
project: hapi
tool: pi
status: active
confidence: high
created: 2026-09-11
updated: 2026-12-26
tags: [pi, deepseek, gateway, fleet, swop, allowlist, models]
---

## Pi 的有效模型清單

改模型 ID 時，只換指定模型。保留所有其他模型、provider、default provider/model/thinking 與非互動行為。

Pi 的可用模型在每個 home 的 `~/.pi/agent/` 由兩處共同決定，只改一處不會生效。Pi 1.10.0 已不載入 `pi-model-filter`，`model-filter.json` 不再起作用。

1. `~/.pi/agent/settings.json` 的 `enabledModels`、`defaultProvider`/`defaultModel`。`enabledModels` 控制 Pi 預設與循環選擇，不能用來判斷完整 catalog。
2. `~/.pi/agent/extensions/strict-model-allowlist.ts` 的 `allowed` Set，這是真正擋模型的地方；runtime 對非清單模型報 `not found` 或 `blocked by strict-model-allowlist`。在常駐 session 內限制 API 呼叫。

自訂 provider（例如 `opencode-go`）另外在 `models.json`。隔離測試使用同一個 provider 的清單內外各一個模型：單靠 `enabledModels` 或加上 `pi-model-filter` 時 RPC 會列出兩者，載入 `strict-model-allowlist.ts` 後只列出清單內的模型。

- `~/.local/bin/pi` 可能是 `pi-safe` wrapper 或 shell alias，有獨立的 `awk` allowlist。Pi 0.85.x 的 `pi --list-models` 直接讀 `ModelRuntime`，不會跑 extension 的 `session_start`。CLI、HAPI RPC picker 與 ACP 是不同消費入口，必須逐一讀回。
- 新 ID 必須出現在 `models.json` 的 `providers["opencode-go"].models`。內建 provider 的舊 catalog 可能來自 `models-store.json`，光改 `enabledModels` 不會建立新模型。

先用 `command -v pi` 與 symlink／alias 檢查找出實際入口，再在 session 讀 `ctx.modelRegistry.getAll()/getAvailable()`，用 `GET /api/machines/:id/pi-models` 驗證 HAPI picker。發現 `RPC handler not registered` 時先查 runner 註冊狀態。

`pi --list-models` 不列 OAuth provider（openai-codex 不會出現），也會繞過 allowlist（swop 會列出全部），不能當證據。要用實際呼叫：允許的模型 `pi -p --no-tools --model openai-codex/<id>:low "Reply with exactly: ok" </dev/null` 回 `ok`，移除的模型要報錯。透過 ssh 跑時 stdin 要接 `</dev/null`，否則 pi 會吃掉後續腳本。

Fleet homes：Mac、mazu（athena 共用）、cthulhu（valkyrie 共用）、su_zeus、oracle、swop（Windows，`ssh -o HostName=100.69.9.16 swop`，公網 IP 常 timeout）。Python 腳本用 `ssh host python3 - < script` 推送，swop 用 `python -`。各機 codex OAuth refresh token 各自獨立。

- 2026-12-13：GPT 改為 `gpt-6.3-astra`、`gpt-6.2-sol`、`gpt-6.1-terra`、`gpt-6-luna`（與 Codex allowlist 相同），移除 muse 與 ninfer。
- 2026-12-26：移除 `gpt-daybreak-blue-latest`。要改四個 live 檔：`settings.json`、`model-filter.json`、`strict-model-allowlist.ts`，以及不在 repo 快照內的 `models.json`。
- 五個 home（Mac、mazu NFS、zeus 的 swear02、oracle、swop）預設是 `openai-codex/gpt-6.3-astra`。極簡 prompt 由 `extensions/minimal-harness.ts` 只套用在 Astra／Sol，DeepSeek 等其他模型保留 Pi 原廠 prompt。

## Gateway、舊 session 與復原

2026-09 改名將 Pi ID 換成 `opencode-go/deepseek-flash`、`opencode-go/deepseek-pro`。保留 gateway 的舊別名，讓既有 client 可以遷移。CLI 設定仍需依實際 endpoint 的 model ID 配置，尤其不要把本機別名套到官方或 OpenRouter endpoint。

- 在 `config.yaml` 更新 `models.allow`，在 `routing.yaml` 為每個 upstream 設實際可用的 `upstream_model`，例如當時 Command Code 的 `deepseek/deepseek-v4.1-flash` 與 `deepseek/deepseek-v4-pro`。
- 共用 NFS 設定檔只改一次，gateway 在程序啟動時讀取設定，所以每台都要重啟及驗證 `POST /v1/chat/completions` 的回應 `model` 與實際 upstream。單看 `/health` 無法確認路由。
- Pi 會以 `Model "..." is blocked by strict-model-allowlist` 拒絕新啟動時明確指定的舊 ID。已啟動的 session 持有 model 物件，續跑前不用換。重新 resume 如果無法 resolve 舊 ID，可能選用 `currentModel`、預設或第一個可用模型。
- 讀回備份的 mtime、`enabledModels` 與 filter rules，再決定是否還原。當時 `~/.config/deepseek-gateway/backup-<timestamp>-pre-deepseek-rename/` 的部分 `agent__*.json` 雖然名稱寫 pre-rename，實際已含被砍成兩筆的 allowlist。Mac 上確認有效的副本是 Pi 原檔旁的 `.backup-deepseek-rename-20260911-113603`，還原時仍須逐機核對。

## 短時限的空回覆

2026-12-17 實測同一個 Pi gateway 的 `deepseek-flash` 別名，請求同時設定 `reasoning_effort=none` 與 `thinking.type=disabled`，仍見兩種回傳。回應 `model` 為 `deepseek/deepseek-v4.1-flash` 時曾把全部輸出額度花在推理，`finish_reason=length` 且沒有正文。回應為 `deepseek-v4.1-flash` 時曾回報零推理 token 並送出正文。名稱前綴只供追查該次路由。

批次前用代表性任務試跑。每次保留原始回傳型號、結束原因、`usage.completion_tokens` 與 `usage.completion_tokens_details.reasoning_tokens`。兩個 token 數相同且正文空白時，記作沒有交付內容。需要固定推理強度的實驗，先核對上游和實際用量，將不同路由分開記錄。

## Windows swop（2026-12-09 已驗）

gateway 仍由 SYSTEM Scheduled Task `DeepSeek Gateway (SWOP)` 管理，設定在 `<program-data>/DeepSeekGateway`。

swop 離線時錯過的 model ID 改名不會自己補上，上線後要補改 `settings.json` 的 `enabledModels` 與 `extensions/strict-model-allowlist.ts` 兩處。
