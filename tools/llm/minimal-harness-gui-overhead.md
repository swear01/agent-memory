---
title: 量各家 GUI 的預設 context，以及極簡 prompt 在 GUI 怎麼才會生效
scope: tools/llm
status: active
created: 2026-12-21
updated: 2026-12-22
tags: [minimal-harness, context, claude-desktop, codex, antigravity, grok-build, cursor]
---

終端機 launcher 改成極簡，不代表同一家的 GUI 也吃到。每個 GUI 都要開**新對話**，再讀它自己的紀錄確認。

| App | 讓它生效 | 讀實際用量 |
|---|---|---|
| Claude 桌面版 | `~/.claude/settings.json` 的 `"agent": "minimal"`，加 mod `lean-tools@local` | 新 session 的 context usage |
| Codex app | `~/.codex/models.allowlist.json` 內每個模型的 prompt；app 要**完全重開**，執行中的 app-server 保留舊快照 | `~/.codex/sessions/**.jsonl` 的 `session_meta.base_instructions` 長度與第一筆 `token_count` |
| Antigravity | 模型選單 → Main Agent → `minimal`（讀 `~/.gemini/config/agents/minimal.md`）；選一次後新對話沿用，舊對話不變 | `~/.gemini/antigravity/conversations/*.db` 的 `gen_metadata`（protobuf） |
| Grok Build（Cursor） | 沒有換 system prompt 的方法 | 本機對話：`~/.grok/agent-host-daemon/sessions/<id>/session.sqlite` 的 root blob 有各類別 token；雲端對話只在 UI 的 Context Usage 看得到 |

GUI 的 agent 忘記內建瀏覽器或檔案面板時：

- Claude：`lean-tools` 要讓 `preview_start` 和 `show_pane` 保持載入。App 的 prompt 說瀏覽器工具已載入，延後載入時 agent 就以為沒有。
- Codex：瀏覽器和檔案連結的提醒靠全域 `AGENTS.md`，極簡 prompt 沒有。
- Antigravity：自訂 agent 叫內建瀏覽器會得到 `subagent "browser" not found or not allowed to be invoked`，frontmatter 沒有欄位能放行；要用瀏覽器就換回預設 agent 開新對話。檔案連結要用 `file://`。
- Grok Build：不讀全域 `AGENTS.md`，跨專案規則只能放帳號的 Customize → Rules。瀏覽器是 `cursor-ide-browser`，開檔案是 `cursor-app-control` 的 `open_resource`，都要先用 `GetDynamicTools` 查。

容易踩的點：

- Claude 桌面版自己附加約 26,700 字元的 system prompt，關不掉。能省的是工具定義：mod 用 `tool.describe` 回 `isDeferred: true`。`ccd_turn__*` 和 `Claude_Browser__get_page_text`／`read_page` 要保持載入，中途才載入會讓整段 prompt cache 失效。
- `disableClaudeAiConnectors` 只對終端機有效，桌面版不讀 user settings 裡的這項；桌面版自己的開關是整個帳號，會影響網頁版。只想在 Claude Code 拿掉，用 mod 過濾 UUID 名稱的工具。
- Cursor 外掛的 skill 名稱與說明每個新對話都載入，不是「沒用到就沒差」。外掛只能移除、不能停用，而且是整個帳號（含雲端 agent）；移除前先跟使用者確認這個範圍。
- Grok Build 的 Auto 不一定是 Grok：有一次測試實際跑的是 Claude Sonnet 5.5。比較前先看紀錄裡的 `model`。
- agy 自訂 agent 曾被多扣約 4 倍額度（Google 表示已撤回）。額度異常變快時，先用 `AGY_STOCK=1` 對照。

部署到 Linux home 的要點：

- 先 `git pull` skillshare 來源並 `skillshare sync`，再跑 `shelf/tools/minimal-harness/install.py`、Codex catalog 更新、`render-codex-quota`。設定備份在各 home 的 `~/.local/share/minimal-harness-backup-20261221/`。
- 不要在 Linux 跑 `sync-ai-agent-configs.py render-mcp`：它會建立 `~/Library/Application Support/Claude/` 和 Zed 設定。改為 import 該檔案，只對存在的檔案呼叫 `update_json_object`、`update_codex_config`。
- headless 測試沒給核准時，`grok -p` 和 `agy -p` 會「成功」結束（exit 0）但沒跑指令，原廠也一樣，不要當成部署壞掉。Grok 用 `--permission-mode auto`（`acceptEdits` 不夠），agy 用 `--dangerously-skip-permissions`。讓 Grok 用 `grok -p` 開子代理時也要帶 auto。
- Windows `swop`：只裝得上 Pi extension、Grok agent 和 Codex catalog；Claude 與 agy 的 launcher 不支援 Windows，維持原廠。
- 更新 catalog 後核對 `~/.codex/config.toml` 的 `model` 仍在清單內。舊世代不會報錯，只警告 `Model metadata for ... not found`，一句話約 12 萬 token。
- HAPI 驗證用 `hapi spawn-peer --machine <host>`，`--dir` 必須在該 runner 使用者的家目錄底下；zeus runner 是 `swear02`。
