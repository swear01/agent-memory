---
title: Native Claude Code 的隔離邊界與 stream 用量口徑
scope: tools/claude-code
status: active
updated: 2026-12-25
---

在 Linux 實測 Claude Code 2.1.292 的官方訂閱、`-p --output-format stream-json --include-partial-messages` 流程。

隔離 HOME 與 `CLAUDE_CONFIG_DIR` 並不單獨保證只載入指定 project skills。工作目錄的祖先也可能提供 project instructions／skills；乾淨 workspace 應有自己的 git boundary，明確使用 `--setting-sources project`，並核對 debug 中的發現來源與 init registry。該版本實測未發現 `.agents/skills`，project-local `.claude/skills` symlink 指向同一份未修改內容後可發現。不要只以檔案存在就聲稱 skill 已執行，另核對真正的 `Skill` tool call；透過 Bash/Read 閱讀後續 skill procedure 與正式 Skill invocation 應分別列帳。

需要排除祖先規則檔時，實測設定 `claudeMdExcludes`，涵蓋 `**/CLAUDE.md`、`**/CLAUDE.local.md`、`**/AGENTS.md`。自訂 project skills 與 CLI inherent builtin registry 仍須分開報告；不能把 builtin metadata 說成外部自訂 skill 污染，也不能聲稱 registry 完全不存在。

## 用 bwrap 跑乾淨的 headless Claude Code

代跑別人的實驗、或不能讓 agent 看到參考答案時，在 Linux 用 2.1.357 實測可行：

- bwrap 只掛需要的路徑（workspace、`/usr`、`/etc`、工具目錄），`HOME` 給全新空資料夾，個人規則、hooks、memory 就不會載入。
- 登入用環境變數 `CLAUDE_CODE_OAUTH_TOKEN`，值取自 `~/.claude/.credentials.json` 的 `claudeAiOauth.accessToken`，不要放進 argv 或檔案。每次啟動重讀；單次執行中不會更新，先看 `expiresAt` 夠不夠長。
- 關掉所有 MCP：`--strict-mcp-config` 加 `ENABLE_CLAUDEAI_MCP_SERVERS=false`。
- 有背景 sub-agent 時設 `CLAUDE_CODE_PRINT_BG_WAIT_CEILING_MS=0`，`-p` 才會等它們做完。
- 專案的 `AGENTS.md` 會自動讀；`.agents/skills` 仍要 symlink 到 `.claude/skills`。
- 看得到答案的角色與看不到的角色要用不同的 `HOME`：session 紀錄會引用讀過的檔案，共用就會洩漏。
- 驗收：在同一個 sandbox 跑 shell，確認答案路徑不存在；跑完再搜尋 `~/.claude/projects/**/*.jsonl`（含 `subagents/`）的工具呼叫。

## 乾淨環境要自己帶成本設定

全新 `HOME` 不會讀到個人的 `settings.json`，長流程要在啟動環境明確設定：

- `CLAUDE_CODE_SUBAGENT_PROMPT_CACHE_TTL=1h`：subagent 預設只有 5 分鐘，訂閱也一樣。會停下來等其他 agent、之後再被叫醒的流程，每次過期都整包重寫 context。一口氣做完的短 subagent 維持 5 分鐘較便宜（1 小時的寫入單價高 60%）。
- `CLAUDE_CODE_PROMPT_CACHE_TTL=1h`：用 API key 時主對話也只有 5 分鐘。
- `CLAUDE_CODE_AUTO_COMPACT_WINDOW=400000`：文件說預設就是 400K，但 2.1.357 的 headless subagent 曾長到 759K 仍未壓縮，原因未明。設了變數後 subagent 會在約門檻的七到九成壓縮。

驗收看 session 檔：subagent 的 `usage.cache_creation` 應只有 `ephemeral_1h_input_tokens`；壓縮會留下 `compactMetadata`（可暫設 100000 並讀大檔測試）。成本異常時，比對兩次 request 的間隔與 `cache_creation_input_tokens`：間隔超過 TTL 又大量寫入就是過期重寫。

## 用量與結束判斷

同一 native CLI process 可以因 background task notification 產生多筆 `type=result`；第一個 `stop_reason=end_turn` 後 process 仍可能存活。不要看到第一筆 result 就終止程序、凍結成果或判定整個流程完成。要結合程序退出、最新 result、背景工具狀態與工作流程最終交付物判斷。

實測跨 `--resume` 的 `total_cost_usd` 與 `modelUsage` 為同一 session 的累計值；應採最後一筆，不能將每次啟動的累計值再相加。每筆 `result.usage` 則可加總，包含同一程序內後續 background notification 的 result。加總後與最後的 `modelUsage` 各類 token 核對。`output_tokens` 已包含 `output_tokens_details.thinking_tokens`，thinking 可另列明細，不能再加回 output。cache read、cache creation 與未快取 input 分別列出。訂閱登入仍可回傳 list-price API-equivalent estimate；它不是實際訂閱扣款。

背景等待工具不要使用會匹配自身 command line 的 `while pgrep -f <script>; ...`。曾確認 synthesis 已退出，但 waiter 的 shell 自己仍含 script 名稱而永遠等待。應追蹤已知 child PID／job handle；若修復既有卡住的 waiter，先驗證完成日誌與精確 parent/cgroup，只終止已確認的監視 shell，保留原生 agent 與工具產物。
