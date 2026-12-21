---
title: Claude Code 用量：compact 門檻、idle compaction 與 fleet 部署
scope: global
status: active
updated: 2026-12-21
---

## Context 上限、auto-compact 與 idle compaction

- `~/.claude/settings.json` 的 `modelSettings.<model>.autoCompactWindow` 控制 compact 門檻，不會減少初始 context 或改變面板的模型上限。使用者規則按家族（2026-12-21）：Fable、Opus 400K，Sonnet 300K，Haiku 100K（Fable 也要，不保留 1M）；`modelSettings` 裡每個 model id 都要各自設定，舊版 id 也要。環境 `CLAUDE_CODE_IDLE_COMPACT_MIN_TOKENS=100000`。100K 當時為合法下限，核對現行安裝及模型後再沿用。
- 部署用 transfer_MAC `python3 scripts/sync-ai-agent-configs.py render-claude-compact`（2026-12-19 #134 起）：依家族合併 `modelSettings`，範圍是四個主模型、已有的項目及本機 catalog 中未棄用的 id，並設 idle 環境變數和 `CLAUDE_CODE_WORKFLOW_MAX_CONCURRENT_AGENTS=32`（接受 1–256；沒設時依 CPU 數，Mac 是 8。生效值看 `--debug-file` 裡的 `workflow: local agents run at most`；同時開多個 workflow 時上限各自計算）；有變動先備份為 `settings.json.bak-compact`。沒有 checkout 的帳號用 `gh api .../contents/scripts/sync-ai-agent-configs.py -H "Accept: application/vnd.github.raw"` 下載後以 `--home "$HOME"` 執行。HAPI runner 帳號要各跑一次。
- zeus 的 HAPI runner 跑在 `swear02`（SSH `su_zeus`，獨立 home），`ssh zeus` 進的是 `swear01`。12-04 只改了 `swear01`；2026-12-19 才發現 `swear02` 只有 opus-5-5 和 sonnet-5-5，Fable 5.2 和 Haiku 停在 1M。mazu 沒有 `su_zeus` 金鑰時，可用 HAPI `spawn_peer` 在 zeus 開 session，以 `swear02` 身分修改。
- 驗證生效要看實際值，不要只看 JSON：用 stream-json 送 `initialize` 再送 `get_context_usage`，確認 `autocompactSource: settings` 及 `maxTokens`（見 [model catalog](model-catalog-sections.md)）。2026-12-21 四個 home（Mac、`swear01` 和 `swear02` 各自跨 lab 主機共用的 NFS home、oracle）都回 Sonnet 300K、Haiku 100K；swop 離線未改。使用者認為舊 overflow id 沒設也無妨。
- 減少初始 context 時，先查不需要的 MCP／plugin，使用 `/mcp`、`disabledMcpjsonServers`、`--strict-mcp-config` 或 `enabledPlugins`。當時工具 schema 可 deferred，單純計已載入工具數不能核定接下來的用量。
- 內建 idle compaction 只在 interactive terminal 生效；Desktop Code 使用 SDK 路徑。自有 `idle-compact@local` 的來源在 transfer_MAC `stow/agents/.agents/claude-plugins`，Mac 從 repo 載入，Linux 從 `~/.claude/local-plugins` 複本載入。程式在 `mods/idle-compact/hooks/register.ts`，閒置 50 分鐘且 ≥100K compact、超過 56 分鐘略過。Desktop 拒絕直接 compact 時 fallback 到 `/compact`。測過 mock-clock，未觀察真實 idle 觸發。Windows 部署只改 settings，沒有 plugin。
- Archive 後已無存活程序可 compact。接近五小時使用上限由 handoff 收工；Desktop 用 `get_usage`，CLI statusline 讀 `rate_limits`。當時 hook 讀不到使用量。
- 獨立 Desktop `start_session` 的 fork 可能忽略指定模型、沿用 parent。按使用者偏好選 Sonnet 與 fresh context；獨立 session 和 subagent 設定分見 [model fallback](subagent-model-force.md)。

當時 fleet readbacks、備份與用量觀察見 `git show 9b2d556e370f3a71736d5dc0a63f3b1e1c8c3a0e:tools/claude-code/usage-compaction-fleet.md`。
