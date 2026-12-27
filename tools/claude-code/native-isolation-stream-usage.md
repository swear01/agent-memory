---
title: 用乾淨環境跑 headless Claude Code：隔離邊界、bwrap 與成本設定
scope: tools/claude-code
status: active
updated: 2026-12-28
tags: [claude-code, headless, isolation, bwrap, cache-ttl, benchmark]
---

用量加總與結束判斷見 [stream 用量與花費帳本](stream-usage-and-cost-ledger.md)；要求結果來自單一模型見 [批次固定模型](pin-model-and-hide-identity-in-batches.md)。

## 哪些東西仍會被載入（2.1.292 實測）

- 只隔離 `HOME` 與 `CLAUDE_CONFIG_DIR` 不夠：工作目錄的祖先也可能提供 project instructions 與 skills。workspace 要有自己的 git boundary，並用 `--setting-sources project`。
- 排除祖先規則檔用 `claudeMdExcludes`，涵蓋 `**/CLAUDE.md`、`**/CLAUDE.local.md`、`**/AGENTS.md`。
- `.agents/skills` 不會被發現，要 symlink 到 project 的 `.claude/skills`。檔案存在不等於 skill 已執行，要核對真正的 `Skill` tool call。CLI 內建的 skill registry 仍在，和自訂 skill 分開報告。

## 用 bwrap 跑（2.1.357，Linux）

- 登入用環境變數 `CLAUDE_CODE_OAUTH_TOKEN`，值取自 `~/.claude/.credentials.json` 的 `claudeAiOauth.accessToken`，不要放進 argv 或檔案。單次執行中不會更新，先看 `expiresAt`；長時間執行見 [登入換新](headless-login-rotation.md)。
- 關掉所有 MCP：`--strict-mcp-config` 加 `ENABLE_CLAUDEAI_MCP_SERVERS=false`。
- 有背景 sub-agent 時設 `CLAUDE_CODE_PRINT_BG_WAIT_CEILING_MS=0`，`-p` 才會等它們做完。
- 看得到答案的角色與看不到的角色要用不同的 `HOME`：session 紀錄會引用讀過的檔案。
- 只問 agent「你看得到哪些規則檔」並得到 `NONE` 不夠：用同一組啟動參數再跑一次故意打開個人設定的對照組，確認同樣的問法會列出規則檔標題。
- 驗收：在同一個 sandbox 跑 shell，確認答案路徑不存在、`/etc/claude-code` 沒有全機設定；每個 run 啟動時看 init 事件，skills、slash commands、plugins 不只有預期的內建項目就停。
- Pi 會讀 `~/.pi/agent/AGENTS.md`、skills 與 extensions，每個 run 給一個新的 agent 目錄，只放憑證、模型清單和 settings。

## 乾淨環境要自己帶成本設定

- `CLAUDE_CODE_SUBAGENT_PROMPT_CACHE_TTL=1h`：subagent 預設只有 5 分鐘，會停下來等其他 agent 的流程每次過期都整包重寫 context。一口氣做完的短 subagent 維持 5 分鐘較便宜（1 小時的寫入單價高 60%）。
- `CLAUDE_CODE_PROMPT_CACHE_TTL=1h`：用 API key 時主對話也只有 5 分鐘。
- `CLAUDE_CODE_AUTO_COMPACT_WINDOW=400000`：文件說預設就是 400K，但 headless subagent 曾長到 759K 仍未壓縮，原因未明。設了之後會在約門檻的七到九成壓縮。

驗收看 session 檔：subagent 的 `usage.cache_creation` 應只有 `ephemeral_1h_input_tokens`，壓縮會留下 `compactMetadata`。兩次 request 間隔超過 TTL 又大量寫入 cache，就是過期重寫。
