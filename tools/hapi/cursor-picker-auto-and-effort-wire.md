---
title: Cursor ACP 參數式模型：picker Auto 是 CLI auto，且 effort 不可遺失
scope: tools/hapi
tool: HAPI Cursor ACP launcher
status: active
confidence: high
evidence: >-
  在 swever 以 cursor-agent 2026.09.10-fd3934a 對 HAPI 0.29.0.6 產生的 76 筆
  catalog 逐筆做 initialize + session/new，只有 2 筆 spawn-safe；並用 hapi cli
  的 runCursorAcpModelProbe + seedCursorModelsCache 重現同一份 catalog。修正後再以
  真實 ACP session 驗證 36 個 base + 12 個抽樣 sku 可 spawn、effort option 逐模型
  對照。
created: 2026-09-11
updated: 2026-12-22
tags:
  - hapi
  - cursor
  - acp
  - model-picker
  - thought_level
  - auto
---

# Cursor ACP 參數式模型：picker Auto 是 CLI auto，且 effort 不可遺失

## 症狀

看到 `Cannot use this model: grok-4.6[fast=false]` 或 `ACP session/new attempt 1 failed`，先查看實際 spawn argv 與 ACP init 的 `clientCapabilities._meta.parameterizedModelPicker`。

- 同一版 Cursor 帶 capability 會回傳裸 base 和分開的 `configOptions`，不帶則可能回完整 wire。
- 舊 HAPI 將裸 base 與 fast 合成 ID，漏掉該模型必要的 effort。
- 清 cache 後仍會重建同一錯誤 ID；ACP 活躍鎖存在時，缺 cache 還可能直接得到空 catalog。

## 三個不同的 Auto

HAPI Cursor picker 的 **Auto** 必須對到 CLI `agent --model auto`（`agent --list-models` 的 `auto - Auto`）。下面三個不是同一件事：

1. CLI `auto`：spawn 帶 `--model auto`，session.model persist `'auto'`。
2. 省略 `--model`：帳號 / `~/.cursor/cli-config.json` default。
3. ACP `default[]`：live configOptions 裡名叫 Auto 的帳號 default wire。

舊路徑把 picker Auto、省略 --model、ACP default[] 收成同一個 automatic token。#1247/#1248 只把 Default 標籤改名成 Auto，行為沒改：新 session 選 Auto 送 `undefined`；進行中選 Auto 送 `null`，再 `set_config_option` 成 `default[]` 並清掉 stored model。不要再用「選 Auto 來避開壞掉的 parameterized wire、改走帳號 default」當 workaround；那會讓使用者以為在跑 CLI Auto。

## 修正後行為（#1819、#1822）

- 新 Cursor session 選 Auto：persist 並 spawn `--model auto`。其他 flavor 的 `auto` 仍可 omit。
- Picker 沒有 Default/unset 列。`auto` / `default` / `default[]` 都正規成 CLI `auto`。
- 明確使用 `cursor-agent` 並核對 executable；此機器裸 `agent` 曾解析成 Grok，不能因命令名稱相同就當成 Cursor。
- 送原生裸 base，再套用 in-session options：先 set base 並重新讀 `configOptions`，依 `effort`、`reasoning`、`reasoning_effort` 比對，最後才依 category，避免把 `thinking` 開關當 effort。
- Cache v2 忽略舊 envelope。Pinned wire 只記真正 ACK 的選項。
- 舊版 workaround 是選 `auto`（在 #1819 後會傳真正的 CLI Auto），或裸 base。以當時 Cursor 實測，`grok-4.6` 與 `grok-4.6[effort=high,fast=false]` 可用，fast-only 或 effort-only 會失敗。只有 fast 軸的 `composer-2.5[fast=false]` 可用。
- 當時 `gemini-2.5-flash` 兩種 catalog 形式都被 Cursor 拒絕；重測安裝版本再判斷。

## 進行中 session 的 Auto 切換

- 進行中 session：ACP catalog 若有字面 `auto` 才 live `set_config_option`。若只有 `default[]`，拒絕 live Auto（需要重啟才能套 `--model auto`），不要假裝已切換、也不要把 Auto 收成 `default[]`。
- 若 process 是用 `--model auto` spawn 的，可承認仍在使用 Auto；一旦具體模型完全或部分套用，就要清掉這個 spawn 假設。
- 參數式套用可能先成功切 base，再於 fast／effort 失敗。Helper 回報 `partiallyAppliedWireId`，launcher 清除 Auto 假設、同步已確認的模型狀態，再回報失敗；不能回滾顯示成仍在 Auto。
- 沿用 `AsyncLock` 逐一處理所有 live model request，包括 Auto 與 session sync。只靠前端單一 client 的 queue 或 last-writer sequence 不足；另一個 client 可能在具體模型尚未完成時得到假的 Auto 成功回覆。
- 空白且未執行過 turn 的 session 曾被 loadSession 拒絕；完成最小回合後 resume 成功。ACP 回報 `default` 本身不是 CLI Auto 證據。

- 使用者明確選擇保留新建／resume 修正，並要求選單明示即時切換限制。不自動重啟使用中的 session，這次也不新增重啟流程。
- Session picker 在原生 session catalog 缺少字面 `auto` 時，提示「切回需要重啟」。Machine catalog 的 Auto 不能冒充 live capability。新建選單不套用這個提示。

## 驗證

- 看 spawn argv 是否含 `--model auto`，以及 hub session.model 是否為 `auto`。
- 用同二進位對 `initialize` 的兩種 capability 做 `session/new` 對照，再讀目標 session 的 model／effort／fast `currentValue`。picker、argv 與 catalog 都不是實際值。
- 不要把 ACP `default[]` 或省略 `--model` 當成 Auto 成功。
