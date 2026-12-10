---
name: hapi-default-models-per-agent
description: 使用者要的 HAPI 各 agent 預設 model（hub peerSpawnDefaults.models），以及設定頁只能改預設 agent 那一格的限制
metadata:
  type: user
---

使用者指定的 HAPI 各 agent 預設 model（2026-12-10 寫入 hub `peerSpawnDefaults.models`）：

- claude: `opus`
- codex (GPT): `gpt-6.2-sol`（使用者說「Sol」）
- grok: `grok-4.7`
- agy (Gemini): `gemini-pro-orchestrator-neon` = Orchestrator (Neon)。沒設時 agy 自己的預設是 Orchestrator (Carbon)，額度很快用光。

預設 agent 仍是 claude。New Session 切 agent、spawn_peer 沒給 model 時都從這裡帶入。

**Why:** Carbon 很快耗盡；使用者要每個 agent 有自己的預設，存在後端即可。

**How to apply:** Settings → General → Agents 只有一個 model 欄位，只改「目前預設 agent」那格，其他 agent 要用 API：`PUT $HAPI_API_URL/api/hub-settings`，body `{"peerSpawnDefaults":{"models":{"<flavor>":"<id>"}}}`（只合併 models，空字串＝清除該 flavor）。JWT 用 `~/.hapi/settings.json` 的 cliApiToken 打 `POST /api/auth`。新 model 推出時這些釘死的 ID 會過時，查 `agy --output-format=json models`、`grok models`、`~/.codex/models_cache.json` 再更新。設定頁只露出預設 agent 那格是 upstream bug：tiann/hapi#2871。
