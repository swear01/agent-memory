---
title: "Claude Code：auto-compact 門檻、idle compaction 與生效驗證"
scope: tools/claude-code
status: active
updated: 2026-12-28
---

# Claude Code：auto-compact 門檻、idle compaction 與生效驗證

- **門檻。** `~/.claude/settings.json` 的 `modelSettings.<model>.autoCompactWindow`。每個 model id 都要各自設定，舊版 id 也一樣。它不會減少初始 context，也不改變面板顯示的模型上限。當時的下限是 100K。
- **驗證看實際值，不要只看 JSON。** 用 stream-json 送 `initialize`，再送 `get_context_usage`，確認 `autocompactSource: settings` 和 `maxTokens`（見 [model catalog](model-catalog-sections.md)）。
- **背景 runner 用另一個帳號執行時，** 要改那個帳號 home 的設定。
- **內建 idle compaction 只在 interactive terminal 生效。** Desktop 的 Code 分頁走 SDK 路徑。用 plugin 補時，直接 compact 可能被 Desktop 拒絕，要 fallback 到 `/compact`。門檻的環境變數是 `CLAUDE_CODE_IDLE_COMPACT_MIN_TOKENS`。封存後沒有存活的程序，無法再 compact。
- **workflow 並行數。** `CLAUDE_CODE_WORKFLOW_MAX_CONCURRENT_AGENTS` 接受 1–256，沒設時依 CPU 數。生效值看 `--debug-file` 的 `workflow: local agents run at most`；同時開多個 workflow 時上限各自計算。
- 接近五小時用量上限時，Desktop 可用 `get_usage`，CLI 的 statusline 可讀 `rate_limits`；當時 hook 讀不到用量。

subagent 的模型設定另見 [subagent model](subagent-model-force.md)。

私人細節：私人庫 `tools/claude-code/model-and-compaction-settings.md`
