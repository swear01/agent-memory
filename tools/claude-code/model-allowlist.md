---
title: Claude Code 只允許最新模型與 effort 上限：availableModels、maxEffortLevel、Desktop 限制
scope: tools/claude-code
tags: [model, effort, ultracode, availableModels, model-picker, launcher, claude-desktop, hapi, fleet]
status: active
updated: 2026-12-24
---

使用者規則：每個家族只用最新版；指定舊版要換成同家族最新版，不可退回預設 Opus。

## 做法（transfer_MAC）

- 白名單：`scripts/sync-ai-agent-configs.py` 的 `CLAUDE_COMPACT_MODELS`，由 `render-claude-compact` 寫進各 home 的 `~/.claude/settings.json` `availableModels`。放使用者層級，因為 lab 主機有其他 Claude 使用者。
- 舊 ID：Claude Code 會把被擋的完整 ID 換成預設 Opus，`-p` 沒有警告；`modelOverrides` 在 Anthropic API 上無效。因此由 `claude` 入口（`stow/core/.local/bin/claude`、`scripts/windows/claude-launcher.cs`）把 `--model` 與 `ANTHROPIC_MODEL` 的舊 ID 換成家族 alias。
- 出新模型時新版會先被擋：改 `CLAUDE_COMPACT_MODELS`，每個 home 重跑 `render-claude-compact`。先確認 Claude Code 版本支援新模型。

## Effort

使用者不要 `max`、`ultra`、ultracode。

- Claude：同一個 `render-claude-compact` 寫入 `maxEffortLevel: "xhigh"`、`ultracode: false`、`workflowKeywordTriggerEnabled: false`。`/effort` 的 Ultracode 開關只有 `disableWorkflows` 能移除，會停用全部 workflow，所以不用。
- Codex：`ultra` 只有 Codex 有。Mac app 顯示的等級在 `~/.codex/config.toml` `[desktop] enabled-reasoning-efforts`；app 開著時改，重開後要確認沒被寫回。
- 驗證：`initialize` 回應的 `supportedEffortLevels` 不含 `max`。

## 例外

- Claude Desktop 用 app 內建的 binary，不經過入口；選舊 Sonnet 會跑成 Opus。app 的本機設定解析會讀使用者層級和 managed 的 `availableModels` 並交給介面；managed 有清單時只用 managed。Mac 另裝了 `/Library/Application Support/ClaudeCode/managed-settings.json`（同一份清單，root 擁有），swop 是 `C:\Program Files\ClaudeCode\managed-settings.json`，出新模型時也要改；重開 app 後，Code 分頁本機 session 的「More models」裡舊版全部反灰，提示 `Not on the list of allowed models in a managed settings file on this computer`；「More models」這一列本身仍在，官方文件說 `modelPicker` 在 Desktop 無效，沒有找到移除方法。沒有 sudo 密碼時，用 `osascript ... with administrator privileges` 讓使用者在系統視窗授權。
- 舊 Sonnet session 不帶 `--model` 的 resume 會變成 Opus；要指定 `--model sonnet`。
- agent、skill frontmatter 的完整舊 ID 不經過入口，寫 alias。
- 雲端 session 不讀本機設定。

## 驗證

- 選單：stream-json 送 `initialize`（見 [model catalog](model-catalog-sections.md)），`models[]` 應只剩 default 和四個 alias。HAPI 的選單就是這份清單，快取五分鐘。
- 對應：`claude -p --model <舊 ID> --output-format json`，看 `modelUsage` 的 key。
