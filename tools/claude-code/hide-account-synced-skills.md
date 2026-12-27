---
title: "減少 claude.ai 同步 skill 佔用的 token：移除、skillOverrides 與驗證盲點"
scope: tools/claude-code
status: active
updated: 2026-12-28
tags: [claude-code, claude-desktop, skills, skillOverrides, syncClaudeAiSkills, token]
---

帳號層級的 skill 會同步到 `~/.claude/skills/synced/`。直接刪檔，下次同步會回來。

## 在網頁移除（2026-12-20 實測）

- 位置是 `https://claude.ai/plugins/yours?filter=skills-only`。Anthropic 提供的 skill 只有 `Remove`，沒有開關。`deep-research`、`skill-creator`、`morning`、`import-memory` 移除成功。
- 各機器要等自己下次同步才會消失：桌面版 app 約一個半小時後；沒有桌面版的機器在執行 `claude -p` 時。
- 頁面上沒有 `docs`、`iphone-widget-builder`、`android-widget-builder`。`pptx`、`xlsx`、`docx`、`pdf` 共用 Capabilities 的「Create and edit files」總開關，關掉應會連產檔功能一起失去（未實際關過）。

## 本機設定（`~/.claude/settings.json`）

- 逐個隱藏：`"skillOverrides": {"pptx": "off"}`，值有 `on`、`name-only`、`user-invocable-only`、`off`。
- 全部不同步：`"syncClaudeAiSkills": false`（文件所載，未實測）。
- `skillListingBudgetFraction` 只放寬清單上限，不會省 token。

## 驗證時的盲點

- 看實際載入：`claude -p --verbose --output-format stream-json`，讀 `system/init` 的 `skills`。`skillOverrides` 能隱藏 CLI 內建的 `deep-research`（2.1.353）。
- 一般 CLI **本來就不載入** `anthropic-skills:*`，所以「CLI 清單裡沒有 pptx」不能證明 override 對同步 skill 有效。要在桌面版 Code 開新 session 看清單；該處是否要寫成 `anthropic-skills:<name>` 未驗證。
- 同名 skill 可能有兩份：網頁移除 `deep-research` 後，CLI 內建的那份還在。
