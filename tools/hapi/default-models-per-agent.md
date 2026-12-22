---
title: HAPI 各 agent 的預設 model 單一來源與 pi 的 id 陷阱
scope: tools/hapi
status: active
updated: 2026-12-22
---

## 單一來源

HAPI 各 agent 的預設 model 以 hub 的 `peerSpawnDefaults.models`（`settings.json`）為**唯一真相來源**。筆記與 skill 不再抄寫會過時的版號；`spawn_peer` 未指定模型時直接省略 `model`，讓 hub 套用預設。

- **查詢實際預設**：讀 hub `settings.json` 的 `peerSpawnDefaults.models`。
- **更新預設**：Settings → General → Agents 只有一個 model 欄位，只改「目前預設 agent」那格（upstream bug：tiann/hapi#2871）。其他 agent 用 API：`PUT $HAPI_API_URL/api/hub-settings`，body `{"peerSpawnDefaults":{"models":{"<flavor>":"<id>"}}}`（只合併 `models`，空字串＝清除該 flavor）。JWT 用 `~/.hapi/settings.json` 的 `cliApiToken` 打 `POST /api/auth`，將回傳的 `token` 放進 `Authorization` header（Bearer 形式）。

## 查 live model ID 的入口

- **claude**：四個無版號 alias（`opus`、`fable`、`sonnet`、`haiku`），升級後自動指向最新世代。
- **codex (GPT)**：四個獨立階級（`Astra`、`Sol`、`Terra`、`Luna`），不寫死版號；查 `~/.codex/models.allowlist.json` 或 `~/.codex/models_cache.json`。
- **grok**：查 `grok models`。
- **agy (Gemini)**：查 `agy --output-format=json models`。務必在 hub 明確指定較省額度的 Orchestrator（如 Neon）；沒設時 agy 預設會落到 Orchestrator (Carbon)，額度很快耗盡。
- **pi**：查 `GET /api/sessions/<id>/pi-models` 的 `provider`／`modelId`。

## pi 的 model id 陷阱

**pi 的 model id 必須是 `provider/modelId`。** New Session 的 pi 選項值是 `${provider}/${modelId}`，對不上（或少了 `provider/` 前綴）會靜默退回 `Default`，改用 Pi 自己的 `~/.pi/agent/settings.json` `defaultModel`，而且 log 裡不會出現 `SetSessionConfig`，不會報錯。

**執行中的 pi session 可以中途換模型**（不用重開、context 不掉）：`POST /api/sessions/<id>/model`，body `{"model":"<modelId>"}`（給 bare `modelId`，provider 由 pi 反查；給 `provider/modelId` 會回 `Model cannot be applied yet: provider is not yet known`）。成功的證據是該 session log 的 `Model changed to: <id>`。驗證預設值生效：spawn 一個省略 `model` 的 pi peer，log 開頭須有 `Startup model requested: …` 與 `Startup model applied: …`。
