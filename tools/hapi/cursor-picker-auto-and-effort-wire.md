---
title: "HAPI Cursor：Cannot use this model …[fast=false]，以及 Auto 其實不是 CLI auto"
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, cursor, acp, model-picker, thought_level, effort, auto, parameterizedModelPicker]
---

# HAPI Cursor 的 Auto 與 effort

選單缺模型、選了又跳回見 [Cursor 模型選單](cursor-models-cache-stale.md)。

## `Cannot use this model: grok-4.6[fast=false]`

也可能是 `ACP session/new attempt 1 failed`。先看實際 spawn argv 與 ACP init 的 `clientCapabilities._meta.parameterizedModelPicker`。

- 同一版 Cursor 帶這個 capability 會回傳裸 base 和分開的 `configOptions`，不帶則可能回完整 wire。
- 舊 HAPI 把裸 base 與 fast 合成 ID，漏掉該模型必要的 effort。清 cache 後仍會重建同一個錯誤 ID。
- 舊版可改選裸 base 或 `auto`。實測 `grok-4.6` 與 `grok-4.6[effort=high,fast=false]` 可用，只帶 fast 或只帶 effort 會失敗；只有 fast 軸的 `composer-2.5[fast=false]` 可用。
- 明確使用 `cursor-agent` 並核對執行檔；裸 `agent` 可能是 Grok。

## 三個不同的 Auto

1. CLI `auto`：spawn 帶 `--model auto`，session.model 存 `'auto'`。**Picker 的 Auto 必須是這個。**
2. 省略 `--model`：用帳號或 `~/.cursor/cli-config.json` 的預設。
3. ACP `default[]`：configOptions 裡名叫 Auto 的帳號預設。

舊路徑把三者混成一個（#1247／#1248 只改了標籤）。不要用「選 Auto 走帳號預設」當 workaround，使用者會以為在跑 CLI Auto。

## 修正後的行為（#1819、#1822）

- 新 session 選 Auto 就存並以 `--model auto` 啟動。`auto`／`default`／`default[]` 都正規成 CLI `auto`，picker 沒有 Default 列。其他 agent 的 `auto` 仍可省略。
- 先設裸 base，重新讀 `configOptions`，再依 `effort`、`reasoning`、`reasoning_effort` 比對，最後才依 category，避免把 `thinking` 開關當成 effort。
- Cache v2 忽略舊格式。Pinned wire 只記真正 ACK 的選項。

## 進行中的 session 切換 Auto

- ACP catalog 有字面 `auto` 才能即時切換。只有 `default[]` 時要拒絕並提示「切回需要重啟」，不要假裝已切換，也不自動重啟。Machine catalog 的 Auto 不代表 live 能切。
- 用 `--model auto` 啟動的程序可視為仍在 Auto；具體模型一旦完全或部分套用，就清掉這個假設。
- 可能先切成功 base，再於 fast／effort 失敗。Helper 回報 `partiallyAppliedWireId`，launcher 同步已確認的狀態再回報失敗，不能顯示成仍在 Auto。
- 所有 live model 請求（含 Auto 與 session sync）用 `AsyncLock` 逐一處理。只靠前端的 queue 不夠：另一個 client 可能得到假的成功。
- 沒跑過任何一輪的空 session 曾被 loadSession 拒絕，完成一輪後 resume 就成功。

## 驗證

- 看 spawn argv 是否含 `--model auto`，以及 hub 的 session.model 是否為 `auto`。`default[]` 或省略 `--model` 都不算。
- 其他 model／effort／fast 讀 session 的 `currentValue`；picker、argv 與 catalog 都不是實際值。
