---
title: Claude Code 模型清單：main/overflow 分區與 initialize 回應
scope: tools/claude-code
tags: [model, model-picker, initialize, stream-json, hapi, 1m, context-window, get_context_usage]
status: active
updated: 2026-12-21
---

## 事實（Claude Code 2.1.302 驗證）

- 伺服器下發的 model catalog 每列有 `section: "main" | "overflow" | "deprecated"`。本機快取在 `<home>/.claude/cache/model-catalog/*.json`（`catalog.models[].section`），屬內部格式，不要讓產品程式依賴它。
- TUI `/model` 不會隱藏舊模型：丟掉 `deprecated`，`main` 排前、`overflow` 排後，一次顯示 10 列，其餘捲動（「… +3 models」只是捲動提示，不是隱藏）。claude.ai／desktop 的 picker 才會把 overflow 收進「More models」。
- `--input-format stream-json` 送 `{"type":"control_request","request_id":"x","request":{"subtype":"initialize"}}`，回應的 `response.response.models[]` 只有 `value/resolvedModel/displayName/description/supportsEffort/supportedEffortLevels/...`，**沒有 `section`**。
- 實測：main 4 列剛好是 alias（`opus`→Opus 5.5、`fable`→Fable 5.2、`sonnet`→Sonnet 5.5、`haiku`→Haiku 5.5），overflow 都是完整 id（Fable 5.1、Haiku 4.5、Sonnet 5、Opus 5、Fable 5、Opus 4.8/4.7/4.6），Sonnet 4.6 為 deprecated（2026-12-21 讀本機快取）。但曾出現 main 列是完整 id 的情況（alias 尚未切換時的 `claude-fable-5-1`），所以不能只用 `claude-` 前綴判斷。
- 可靠的推導：依 CLI 順序，某列的 family（`claude-opus-4-7`→`opus`）在前面已出現過，就是 overflow。
- `[1m]` 預設：opus/sonnet/fable/haiku alias 現在都解析到原生 1M 模型，官方文件說 `opus[1m]`/`sonnet[1m]` 對它們「no effect」，`/model` 也沒有 1M 列；只有 Opus 4.6 / Sonnet 4.6 還需要 `[1m]`。

## 取得實際 context window（2.1.302 驗證）

- `system/init`、`initialize`、assistant `usage` 都沒有 context window 欄位。local mode 的 transcript 也沒有。
- `result.modelUsage[model].contextWindow` 是原始視窗，每回合結束才有。它會反映 `CLAUDE_CODE_DISABLE_1M_CONTEXT`（1,000,000 → 200,000），但不會套用 `autoCompactWindow`。
- stream-json control request `{"subtype":"get_context_usage"}` 回 `response.response.{model,maxTokens,rawMaxTokens,autocompactSource,autoCompactThreshold}`。`maxTokens` 是有效視窗，也就是 `/context` 顯示的值，會套用 DISABLE_1M 和 settings `modelSettings.<model>.autoCompactWindow`（`rawMaxTokens` 也一樣被 cap）。它在回合進行中也能呼叫，回應比第一則 assistant 早。
- 注意：probe 時 prompt iterable 不能結束，否則 stdin 被關，request 永遠等不到回應。
- HAPI remote mode 每次 init 都呼叫一次 `Query.getContextUsage()`，結果優先於 result 的原始值。local mode 沒有 control channel，只能用 env／settings 推斷。

## HAPI 對應

- 2026-10-25 使用者決定：HAPI 的 Claude 模型選單只提供四個 alias（Opus、Fable、Sonnet、Haiku，順序照 `/model`），不再 carry 上游以 initialize 探測模型清單的 PR #1948。四個 alias 都支援全部五級 effort；代價是失去固定舊版本和依模型縮減 effort。
- context 預算 fallback 和 CLI 第一回合 seed 都把 alias 與任何 `[1m]` 視為 1M，因為 local mode 永遠走 fallback。
