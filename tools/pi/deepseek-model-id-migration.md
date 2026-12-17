---
title: Pi fleet 的 DeepSeek model ID 遷移與模型白名單
scope: tools/pi
project: hapi
tool: pi
status: active
confidence: high
created: 2026-09-11
updated: 2026-12-17
tags: [pi, deepseek, gateway, model-filter, fleet, swop]
---

## Pi 的有效模型清單

改模型 ID 時，只換指定模型。保留所有其他模型、provider、default provider/model/thinking 與非互動行為。2026-09-11 曾順便把 allowlist 改到只剩兩個 DeepSeek ID，HAPI picker 因此遺失 Codex、Meta 與 Qwen，次日從改名前的各機備份復原。

- `~/.pi/agent/settings.json` 的 `enabledModels` 控制 Pi 預設與循環選擇，不能用來判斷完整 catalog。
- Pi 1.10.0 移除 `pi-model-filter` 後，舊 `model-filter.json` 僅供回復。隔離測試使用同一個 provider 的清單內外各一個模型，單靠 `enabledModels` 或加上 `pi-model-filter` 時 RPC 會列出兩者，載入 `strict-model-allowlist.ts` 後只列出清單內的模型。
- `~/.pi/agent/extensions/strict-model-allowlist.ts` 在常駐 session 內限制 API 呼叫。除了 `allowed` Set，Meta 的放行還涉及 `includes`  的特殊分支。
- `~/.local/bin/pi` 可能是 `pi-safe` wrapper 或 shell alias，有獨立的 `awk` allowlist。Pi 0.85.x 的 `pi --list-models` 直接讀 `ModelRuntime`，不會跑 extension 的 `session_start`。CLI、HAPI RPC picker 與 ACP 是不同消費入口，必須逐一讀回。
- 新 ID 必須出現在 `models.json` 的 `providers["opencode-go"].models`。內建 provider 的舊 catalog 可能來自 `models-store.json`，光改 `enabledModels` 不會建立新模型。

先用 `command -v pi` 與 symlink／alias 檢查找出實際入口，再在 session 讀 `ctx.modelRegistry.getAll()/getAvailable()`，用 `GET /api/machines/:id/pi-models` 驗證 HAPI picker。發現 `RPC handler not registered` 時先查 runner 註冊狀態。2026-09-12 用這個 API 已讀回六台 Linux 與 Mac 的非 DeepSeek 模型與新 ID，當時未驗證 Windows swop。

## Gateway、舊 session 與復原

2026-09 改名將 Pi ID 換成 `opencode-go/deepseek-flash`、`opencode-go/deepseek-pro`。保留 gateway 的舊別名，讓既有 client 可以遷移。CLI 設定仍需依實際 endpoint 的 model ID 配置，尤其不要把本機別名套到官方或 OpenRouter endpoint。

- 在 `config.yaml` 更新 `models.allow`，在 `routing.yaml` 為每個 upstream 設實際可用的 `upstream_model`，例如當時 Command Code 的 `deepseek/deepseek-v4.1-flash` 與 `deepseek/deepseek-v4-pro`。舊 Bun gateway 的 route 和 failback 見 [封存操作筆記](../../archive/projects/deepseek-latch-gateway/fleet-routing-and-failback.txt)。
- 共用 NFS 設定檔只改一次，gateway 在程序啟動時讀取設定，所以每台都要重啟及驗證 `POST /v1/chat/completions` 的回應 `model` 與實際 upstream。單看 `/health` 無法確認路由。
- Pi 會以 `Model "..." is blocked by strict-model-allowlist` 拒絕新啟動時明確指定的舊 ID。已啟動的 session 持有 model 物件，續跑前不用換。重新 resume 如果無法 resolve 舊 ID，可能選用 `currentModel`、預設或第一個可用模型。
- 讀回備份的 mtime、`enabledModels` 與 filter rules，再決定是否還原。當時 `~/.config/deepseek-gateway/backup-<timestamp>-pre-deepseek-rename/` 的部分 `agent__*.json` 雖然名稱寫 pre-rename，實際已含被砍成兩筆的 allowlist。Mac 上確認有效的副本是 Pi 原檔旁的 `.backup-deepseek-rename-20260911-113603`，還原時仍須逐機核對。

## 短時限的空回覆

2026-12-17 實測同一個 Pi gateway 的 `deepseek-flash` 別名，請求同時設定 `reasoning_effort=none` 與 `thinking.type=disabled`，仍見兩種回傳。回應 `model` 為 `deepseek/deepseek-v4.1-flash` 時曾把全部輸出額度花在推理，`finish_reason=length` 且沒有正文。回應為 `deepseek-v4.1-flash` 時曾回報零推理 token 並送出正文。名稱前綴只供追查該次路由。

批次前用代表性任務試跑。每次保留原始回傳型號、結束原因、`usage.completion_tokens` 與 `usage.completion_tokens_details.reasoning_tokens`。兩個 token 數相同且正文空白時，記作沒有交付內容。需要固定推理強度的實驗，先核對上游和實際用量，將不同路由分開記錄。

## Windows swop 已驗（2026-12-09）

`GET /api/machines/:id/pi-models` 讀回 swop 有兩個新 DeepSeek ID 和 Codex、Meta 模型；另外各開一個 HAPI Pi session 指定 `opencode-go/deepseek-flash`、`opencode-go/deepseek-pro`，兩個都有回覆。gateway 仍由 SYSTEM Scheduled Task `DeepSeek Gateway (SWOP)` 管理，設定在 `<program-data>/DeepSeekGateway`。

swop 離線時錯過的 model ID 改名不會自己補上：2026-09-28 的 `meta/muse-spark-1.2-contributor` → `1.3` 到這天才補，要改 `settings.json` 的 `enabledModels`、`model-filter.json`、`extensions/strict-model-allowlist.ts` 三處。swop 的 picker 沒有 `valkyrie-ninfer/qwen3.8-27b`，雖然三處設定都有它；原因未查。

部署明細、當時的 Windows 步驟、備份與驗證可由 `git show 54da0f0adfdb3dacb3bca59a729b12975d44ec9b:tools/pi/deepseek-model-id-migration.md` 追溯。設定來源修正見 transfer_MAC PR #46、#47。
