---
title: 各家 coding agent GUI 的預設 context：極簡 prompt 怎麼才會生效、怎麼量
scope: tools/llm
status: active
updated: 2026-12-28
tags: [context, system-prompt, claude-desktop, codex, antigravity, grok-build, cursor]
---

# 各家 coding agent GUI 的預設 context

終端機改成極簡 prompt，不代表同一家的 GUI 也吃到。每個 GUI 都要開**新對話**，再讀它自己的紀錄確認。

| App | 讓它生效 | 讀實際用量 |
|---|---|---|
| Claude 桌面版 | `~/.claude/settings.json` 的 `"agent": "<自訂 agent>"` | 新 session 的 context usage |
| Codex app | 自訂 model catalog 內每個模型的 prompt；app 要**完全重開**，執行中的 app-server 保留舊快照 | `~/.codex/sessions/**.jsonl` 的 `session_meta.base_instructions` 長度與第一筆 `token_count` |
| Antigravity | 模型選單 → Main Agent → 自訂 agent（`~/.gemini/config/agents/<name>.md`）；選一次後新對話沿用，舊對話不變 | `~/.gemini/antigravity/conversations/*.db` 的 `gen_metadata`（protobuf） |
| Grok Build（Cursor） | 沒有換 system prompt 的方法 | 本機對話看 `~/.grok/agent-host-daemon/sessions/<id>/session.sqlite` 的 root blob；雲端對話只在 UI 的 Context Usage |

## Claude 桌面版

- app 自己附加約 26,700 字元的 system prompt，關不掉。能省的是工具定義：mod 用 `tool.describe` 回 `isDeferred: true`。`ccd_turn__*` 和 `Claude_Browser__get_page_text`／`read_page` 要保持載入，中途才載入會讓整段 prompt cache 失效。
- user settings 的 `disableClaudeAiConnectors` 只對終端機有效。桌面版的開關是整個帳號，會影響網頁版；只想在 Claude Code 拿掉，用 mod 過濾 UUID 名稱的工具。
- 用沒有顯示在視窗的 session 測，`show_pane` 會失敗，agent 才改用 `open`，不要當成它忘了內建瀏覽器。
- `local` marketplace 的外掛直接從來源資料夾載入，只改 `~/.claude/plugins/cache` 沒有效果。

## Codex

- 極簡 prompt 下，它會用 shell 的 `open` 開檔案和網頁，結果跑到外部 app。可用 `SessionStart` hook 提醒；桌面版才有環境變數 `CODEX_INTERNAL_ORIGINATOR_OVERRIDE=Codex Desktop`，可用來避開終端機。改 hook 後要重開 app。
- 更新 catalog 後，核對 `~/.codex/config.toml` 的 `model` 仍在清單內。不在時只警告 `Model metadata for ... not found`，一句話約 12 萬 token。

## Antigravity（agy）

- 自訂 agent 叫任何內建子代理都得到 `subagent "browser" not found or not allowed to be invoked`，GUI 和終端機都一樣，是[上游 bug](https://github.com/google-antigravity/antigravity-cli/issues/1225)。`inheritCustomizations`、`allowedSubagents`、先 `define_subagent` 再轉叫都沒用。要用瀏覽器就換回預設 agent 開新對話。

## Grok Build 與 Cursor

- 不讀全域 `AGENTS.md`，跨專案規則只能放帳號的 Customize → Rules。
- 外掛的 skill 名稱與說明每個新對話都載入。外掛只能移除、不能停用，而且範圍是整個帳號（含雲端 agent）。
- Auto 不一定是 Grok，曾實際跑到別家模型。比較前先看紀錄裡的 `model`。

## Headless 測試

- 沒給核准時，`grok -p` 和 `agy -p` 會 exit 0 但沒跑指令，原廠設定也一樣。Grok 用 `--permission-mode auto`（`acceptEdits` 不夠），agy 用 `--dangerously-skip-permissions`，只在可丟棄的環境使用。

私人細節：用 qmd.sh --private 搜尋「minimal harness」
