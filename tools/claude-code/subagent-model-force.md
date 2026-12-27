---
title: "Claude Code subagent 用哪個模型：解析順序、FORCE 與 Desktop"
scope: tools/claude-code
status: active
updated: 2026-12-28
---

# Claude Code subagent 用哪個模型：解析順序、FORCE 與 Desktop

## 解析順序（官方文件，2026-10 查）
- spawn 參數 → frontmatter `model`（`inherit` 是主 model）→ `CLAUDE_CODE_SUBAGENT_MODEL` → 主 model。
- `CLAUDE_CODE_SUBAGENT_MODEL_FORCE=1` 會忽略前兩者，內建 agent 指定的 Haiku 也會被蓋掉。只想改預設時不要設 FORCE。
- 沒有 FORCE、env 設 Sonnet 時：`claude-code-guide` 跑 Haiku，general-purpose 跑 Sonnet，Explore 和 Plan 跟主 model。要 Explore 用 Haiku，得自訂同名 agent 並寫 `model: haiku`。
- 背景任務（`--resume` 摘要、`/usage` 等）用 `ANTHROPIC_DEFAULT_HAIKU_MODEL`；`ANTHROPIC_SMALL_FAST_MODEL` 已 deprecated。
- Haiku session 進 plan mode 會升級成 Sonnet。`opusplan` 是 Opus 規劃、Sonnet 執行，沒有 Haiku 執行的組合。

## Desktop 與 CLI
- Desktop 的 Code 分頁跑 app 內建的 Claude Code（`~/Library/Application Support/Claude/claude-code/<version>/`），不經過 PATH 上的 wrapper，版本可能與 CLI 不同。
- 兩者共用 `~/.claude/`，settings.json 的 `env` 在 Desktop session 也生效。但 app UI 選的 `--model`、`--effort` 會覆蓋同名設定。
- Desktop 的 `start_session` 開的是獨立 session，不是 subagent，不讀 `CLAUDE_CODE_SUBAGENT_MODEL`；沒指定 model 時繼承 parent 的 model 與 effort。`set_session_model` 從下一個 turn 才生效。
- 指定舊模型 ID 可能變成 Opus，見 [model allowlist](model-allowlist.md)。

## 未確認
- subagent 的 effort 預設值，以及 CLI 沒設 `effortLevel` 時的預設值。

私人細節：私人庫 `tools/claude-code/model-and-compaction-settings.md`
