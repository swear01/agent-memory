---
title: "Claude Code 限制可用模型與 effort：availableModels、maxEffortLevel、Desktop 限制"
scope: tools/claude-code
status: active
updated: 2026-12-28
---

# Claude Code 限制可用模型與 effort：availableModels、maxEffortLevel、Desktop 限制

## 模型白名單
- `~/.claude/settings.json` 的 `availableModels` 限制可選模型。放在使用者層級，不影響同一主機的其他人。
- **指定舊版卻跑成 Opus。** 被擋的完整 ID 會換成預設 Opus，`-p` 沒有警告。`modelOverrides` 在 Anthropic API 上無效。可在 `claude` 前放 wrapper，把 `--model` 和 `ANTHROPIC_MODEL` 的舊 ID 換成家族 alias。
- 舊 Sonnet session 不帶 `--model` 的 resume 也會變成 Opus，要指定 `--model sonnet`。
- agent、skill frontmatter 的完整舊 ID 不經過 wrapper，直接寫 alias。
- 出新模型時會先被自己的白名單擋住。先確認 Claude Code 版本支援，再更新清單。
- 雲端 session 不讀本機設定。

## Effort
- `maxEffortLevel: "high"`、`ultracode: false`、`workflowKeywordTriggerEnabled: false`。`/effort` 的 Ultracode 開關只有 `disableWorkflows` 能移除，但會停用全部 workflow。
- Codex Mac app 顯示的等級在 `~/.codex/config.toml` 的 `[desktop] enabled-reasoning-efforts`。app 開著時改，重開後要確認沒被寫回。

## Claude Desktop
- 用 app 內建的 binary，不經過 wrapper。介面讀使用者層級和 managed 的 `availableModels`，有 managed 清單時只用 managed。macOS 在 `/Library/Application Support/ClaudeCode/managed-settings.json`，Windows 在 `C:\Program Files\ClaudeCode\managed-settings.json`，需要管理員權限。
- 重開 app 後，「More models」裡被擋的版本會反灰，提示 `Not on the list of allowed models in a managed settings file on this computer`。那一列本身移除不了，`modelPicker` 在 Desktop 無效。
- effort 選單來自帳號的模型目錄，不看 `maxEffortLevel`，仍會列出 Extra、Max，但 binary 會把強度壓到上限。managed 的 `lockedEffortLevel` 會固定成單一等級，連較低的都不能選。

## 驗證
- stream-json 送 `initialize`（見 [model catalog](model-catalog-sections.md)），看 `models[]` 和 `supportedEffortLevels`。
- `claude -p --model <舊 ID> --output-format json`，看 `modelUsage` 的 key。
- 用 `--effort max` 跑一次，Bash 裡的 `$CLAUDE_EFFORT` 應是上限值。

私人細節：私人庫 `tools/claude-code/model-and-compaction-settings.md`
