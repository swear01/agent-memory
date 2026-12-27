---
title: HAPI 各 agent 的預設 model（peerSpawnDefaults）、New Session 沒套用，與 pi 的 id 陷阱
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, model, peerSpawnDefaults, new-session, localStorage, pi]
---

## 預設存在哪裡

HAPI 各 agent 的預設 model 是 hub `settings.json` 的 `peerSpawnDefaults.models`。`spawn_peer` 省略 `model` 時，hub 會套用它。

- **Web 只能改一格。** Settings → General → Agents 只有一個 model 欄位，改的是「目前預設 agent」那格（upstream bug：tiann/hapi#2871）。其他 agent 用 API：`PUT $HAPI_API_URL/api/hub-settings`，body `{"peerSpawnDefaults":{"models":{"<flavor>":"<id>"}}}`。只合併 `models`，空字串＝清除該 flavor。
- JWT 的取得見 [hub 唯讀 API](hub-read-only-api.md)；token 是 `~/.hapi/settings.json` 的 `cliApiToken`，不要印出。
- 不必重啟 hub 就生效。已開著的網頁要重新整理，既有 session 不會跟著換。

## 設好了，Web 的 New Session 仍帶入別的值

症狀：New Session 多半帶入 Default／auto，`spawn_peer` 沒指定 model 時卻正常。

原因：Web 在瀏覽器 localStorage 以「機器＋agent」記住上次的啟動設定（`hapi:newSession:launchSettings:v1:*`），優先序高於 hub 的預設。每次建立都會寫入，沒選 model 也會存成 `auto`，所以同一台機器只要開過一次，hub 預設就不再生效。換一個沒開過 session 的瀏覽器，那裡會套用 hub 預設，就是這個問題。

- 修正是 [#2713](https://github.com/tiann/hapi/pull/2713)：model 和權限一律由 hub 帶入，表單上手動改的只用那一次。2026-12-01 時未合併，先查你用的版本有沒有帶。
- 沒有修正的版本：每次手動選；清掉上述鍵只管一次，下次建立又會寫回。

## 查 live model ID 的入口

- **agy (Gemini)**：`agy --output-format=json models`。沒設預設時 agy 會落到 Orchestrator (Carbon)，額度很快耗盡；想省額度就在 hub 明確指定較輕的（如 Neon）。
- **pi**：`GET /api/sessions/<id>/pi-models` 的 `provider`／`modelId`。

## pi 的 model id 陷阱

**Hub 預設裡 pi 的 model id 必須是 `provider/modelId`。** 少了 `provider/` 前綴或對不上，會靜默退回 `Default`，改用 Pi 自己的 `~/.pi/agent/settings.json` `defaultModel`。log 裡不會出現 `SetSessionConfig`，也不會報錯。

**執行中的 pi session 可以中途換模型**，context 不掉：`POST /api/sessions/<id>/model`，body `{"model":"<modelId>"}`。這裡反過來要給 bare `modelId`，provider 由 pi 反查；給 `provider/modelId` 會回 `Model cannot be applied yet: provider is not yet known`。成功的證據是 session log 的 `Model changed to: <id>`。

驗證預設值生效：spawn 一個省略 `model` 的 pi peer，log 開頭須有 `Startup model requested: …` 與 `Startup model applied: …`。
