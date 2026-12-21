---
title: HAPI 各 agent 的預設 model 與 pi 的 id 陷阱
scope: tools/hapi
status: active
updated: 2026-12-21
---

使用者指定的 HAPI 各 agent 預設 model（hub `peerSpawnDefaults.models`）：

- claude: `opus`
- codex (GPT): `gpt-6.2-sol`（使用者說「Sol」）
- grok: `grok-4.7`
- agy (Gemini): `gemini-pro-orchestrator-neon` = Orchestrator (Neon)。沒設時 agy 自己的預設是 Orchestrator (Carbon)，額度很快用光。
- pi: `opencode-go/deepseek-flash`（2026-12-14 修正；見下方 id 規則）

預設 agent 仍是 claude。New Session 切 agent、spawn_peer 沒給 model 時都從這裡帶入。

**pi 的 model id 必須是 `provider/modelId`。** New Session 的 pi 選項值是 `${provider}/${modelId}`，對不上就靜默退回 `Default`，於是 spawn 不帶 model，Pi 用它自己的 `~/.pi/agent/settings.json` `defaultModel`（曾長期是 `openai-codex/gpt-6.2-sol`，2026-12-21 起為 `openai-codex/gpt-6.3-astra`）。2026-12-14 的症狀就是 hub 存了 `deepseek-v4.1-flash` 這種不存在的 id，新開的 pi peer 全部變成 GPT-6.2 Sol，而且 log 裡連 `SetSessionConfig` 都不會出現。查真實 id 用 `GET /api/sessions/<id>/pi-models` 的 `provider`/`modelId`。

**Why:** Carbon 很快耗盡；使用者要每個 agent 有自己的預設，存在後端即可。錯 id 不會報錯，只會安靜地跑錯模型幾小時。

**How to apply:** Settings → General → Agents 只有一個 model 欄位，只改「目前預設 agent」那格，其他 agent 要用 API：`PUT $HAPI_API_URL/api/hub-settings`，body `{"peerSpawnDefaults":{"models":{"<flavor>":"<id>"}}}`（只合併 models，空字串＝清除該 flavor）。JWT 用 `~/.hapi/settings.json` 的 cliApiToken 打 `POST /api/auth`，取回來的 `token` 放進 `Authorization` header（Bearer 形式）。新 model 推出時這些釘死的 ID 會過時，查 `agy --output-format=json models`、`grok models`、`~/.codex/models_cache.json` 再更新。設定頁只露出預設 agent 那格是 upstream bug：tiann/hapi#2871。

**執行中的 session 可以中途換模型**（不用重開、context 不會掉）：`POST /api/sessions/<id>/model`，body `{"model":"<modelId>"}`（給 bare modelId，provider 由 pi 從自己的 model list 反查；給 `provider/modelId` 會回 `Model cannot be applied yet: provider is not yet known`）。成功的證據是該 session log 的 `Model changed to: <id>`。驗證預設值生效：spawn 一個 no-model 的 pi peer，log 開頭要有 `Startup model requested: …` 以及 `Startup model applied: …`，否則代表預設又退回 Default。
