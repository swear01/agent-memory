---
title: "Skillshare：跨 agent、跨機器盤點 skill 用量與清理"
scope: tools/skillshare
tool: skillshare
status: active
updated: 2026-12-28
tags:
  - skillshare
  - fleet
  - token-budget
---

**何時用**：要判斷某個 skill 能不能刪除，或要壓低 Claude skill 清單占用的 token。

## 算用量

- `skillshare analyze` 的 usage 只算 Claude 和 Codex 的本機紀錄。刪除前另外掃其他 agent 的 session log（只比對 tool call 的參數）：
  - pi：`~/.pi/agent/sessions`
  - Antigravity：`~/.gemini/antigravity*/brain/*/.system_generated/logs/transcript_full.jsonl`
  - Cursor：`~/.cursor/projects/**/*.jsonl`
  - Grok：`~/.grok/sessions/**/chat_history.jsonl`

## 清理

- 刪除前先搜尋專案設定檔有沒有引用該 skill，用量紀錄看不到這種引用。
- 只在 Claude 用得少、其他 agent 常用的 skill，在 claude target 加 `exclude`，不要刪除。skill 刪除或併入別的 skill 後，各機對應的 `exclude` 也要拿掉。每個獨立 home 的設定都要改。
- 每個 skill 的名稱與說明都常駐在 context（約 50–100 tokens）。同一工具的多個子功能合成一個母 skill：`SKILL.md` 只放子指令分發表和 `argument-hint`，細節放 `references/sub-<name>.md`。
- 遠端 pull 出現 `local changes must be pushed or stashed`，常是 `skillshare upgrade` 留下的檔案。用 `git hash-object` 和 `git rev-parse origin/main:<file>` 比對，內容相同再 `git stash`，然後 pull。
- 找出 target 中不是 symlink 的項目：`[ -L "$e" ] || echo "$e"`。先備份再 sync。Claude 的 `synced` 目錄是 claude.ai 同步 skill 用的，要保留。

**驗證**：清理前後各跑一次 `skillshare analyze claude --no-tui`。claude.ai 同步的 skill 也算在內，那部分在本機來源刪不掉。

私人細節：用 `qmd.sh --private` 搜尋「Skillshare fleet 升級」
