---
title: Claude Code 模型清單：main/overflow 分區與 initialize 回應
scope: tools/claude-code
tags: [model, model-picker, initialize, stream-json, hapi, 1m, context-window, get_context_usage]
status: active
updated: 2026-12-28
---

## 事實（Claude Code 2.1.302 上驗證）

- 伺服器下發的 model catalog 每列有 `section: "main" | "overflow" | "deprecated"`。本機快取在 `<home>/.claude/cache/model-catalog/*.json`（`catalog.models[].section`），屬內部格式，產品程式不要依賴它。
- TUI `/model` 不會隱藏舊模型：丟掉 `deprecated`，`main` 排前、`overflow` 排後，一次顯示 10 列，其餘捲動（「… +3 models」只是捲動提示，不是隱藏）。claude.ai／desktop 的 picker 才會把 overflow 收進「More models」。
- `--input-format stream-json` 送 `{"type":"control_request","request_id":"x","request":{"subtype":"initialize"}}`，回應的 `response.response.models[]` 只有 `value/resolvedModel/displayName/description/supportsEffort/supportedEffortLevels/...`，**沒有 `section`**。
- main 列通常是 alias（`opus`、`fable`、`sonnet`、`haiku`），overflow 列是完整 id；但 alias 尚未切換時，main 列也可能是完整 id（例如 `claude-fable-5-1`），所以不能只用 `claude-` 前綴判斷。
- 可靠的推導：依 CLI 順序，某列的 family（`claude-opus-4-7`→`opus`）在前面已出現過，就是 overflow。
- `[1m]`：opus/sonnet/fable/haiku alias 現在都解析到原生 1M 模型，官方文件說 `opus[1m]`/`sonnet[1m]` 對它們 no effect，`/model` 也沒有 1M 列；只有 Opus 4.6 / Sonnet 4.6 還需要 `[1m]`。

- 升級到支援新模型的 CLI 後，第一次 `initialize` 仍可能把 `opus` 解析成上一代，同時更新快取；第二次才回新模型（2.1.354 實測）。驗證時跑兩次，以 `resolvedModel` 或 transcript 裡的模型 ID 為準。
- `modelSettings` 以完整模型 ID 為鍵，換代後舊鍵不會套到新模型，例如 `autoCompactWindow` 要替新 ID 另外寫。

## 取得實際 context window

- `system/init`、`initialize`、assistant `usage` 都沒有 context window 欄位。local mode 的 transcript 也沒有。
- `result.modelUsage[model].contextWindow` 是原始視窗，每回合結束才有。它會反映 `CLAUDE_CODE_DISABLE_1M_CONTEXT`（1,000,000 → 200,000），但不會套用 `autoCompactWindow`。
- 要看有效視窗（也就是 `/context` 顯示的值），用 stream-json control request `{"subtype":"get_context_usage"}`，回傳 `response.response.{model,maxTokens,rawMaxTokens,autocompactSource,autoCompactThreshold}`。`maxTokens` 會套用 DISABLE_1M 和 settings `modelSettings.<model>.autoCompactWindow`（`rawMaxTokens` 也一樣被 cap）。回合進行中也能呼叫，回應比第一則 assistant 早。
- probe 時 prompt iterable 不能結束，否則 stdin 被關，request 永遠等不到回應。
- HAPI remote mode 每次 init 都呼叫一次 `Query.getContextUsage()`，結果優先於 result 的原始值。local mode 沒有 control channel，只能用 env／settings 推斷。

## 用這份清單做模型選單

- 只列四個 alias（Opus、Fable、Sonnet、Haiku）最簡單，都支援全部五級 effort；代價是不能固定舊版本，也不能依模型縮減 effort。要擋舊版可用 [availableModels](model-allowlist.md)。
- 拿不到實際視窗、只能用 fallback 時，把 alias 與任何 `[1m]` 都當成 1M。

私人細節：私人庫 `tools/claude-code/model-and-compaction-settings.md`
