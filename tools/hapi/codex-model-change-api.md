---
title: 改 Codex session 的模型與 effort（HAPI API）
scope: tools/hapi
status: active
updated: 2026-12-22
tags: [hapi, codex, model, effort, api, goal]
---

# 改 Codex session 的模型與 effort（HAPI API）

## 基本 API

- `POST /api/sessions/<id>/model {"model":"gpt-6.2-sol"}` 可以用。同時帶 `effort` 會回 400：`Effort can only be sent with a model change for Claude and Antigravity sessions`。
- effort 要另外打 `POST /api/sessions/<id>/model-reasoning-effort {"modelReasoningEffort":"high"}`。
- session 正忙時，兩個 API 都可能回 409 `Native settings update is not confirmed; reconnect before retrying`。等它閒下來再改，或直接用 `spawn-peer --model ... --effort ...` 重開。
- 要確認模型有沒有生效，讀 `GET /api/sessions/<id>`，看 `model` 和 `modelReasoningEffort`。程序參數只反映啟動時的值；沒帶 `--model` 啟動的 session 用的是該機 `~/.codex/config.toml` 的預設。

## 認證與 UA

- JWT 的取得方式：`POST /api/auth {"accessToken": <cli token>}`。可以借用 `hapi-session-control/scripts/archive-peer.py` 的 `call()`/`token()`。
- 自己用 Python `urllib` 打經 Cloudflare 的 hub 時要設 `user-agent`，預設 UA 會被擋成 403 `error code: 1010`。

## 新 model 看得到但程序跑不動

- `GET` 看到新 `model` 不代表程序跑得動。舊 session 的 app-server 版本固定在啟動時（`ps` 看 `~/.local/codex-<版本>/`）。
- 目標模型的 `minimal_client_version` 比 session 的 app-server 新時（例：`gpt-6.3-astra` 要 0.177.0，session 跑 0.172.0），hub 照樣回 `ok`，但下一輪會失敗：`model is not supported when using Codex with a ChatGPT account`。
- 先用那個版本的 binary 跑 `codex exec -m <model>` 驗證；不支援就先把模型改回去，再遷移程序。

## 遷移程序換新版 app-server

1. 請 peer 寫好交接檔，把 goal 設成 `paused`（不是 `complete`），然後結束當輪。
2. 確認 `thinking:false`、app-server 底下沒有 shell 子程序後，`POST /archive` 再 `POST /resume`，程序就會換成已安裝的新版，歷史和 goal 都保留。
3. 接著改 model 和 effort，再請 peer 把 goal 恢復成 active。
4. 驗證要看 rollout 最新 `turn_context.model`／`effort`，以及 `~/.codex/goals_1.sqlite` 的 `thread_goals.status`。

`gpt-6.3-astra` 另有 `persistent` effort，適合長時間持續的任務。
