---
title: HAPI × Antigravity (agy) transport、model effort 與登入排查
scope: tools/antigravity
tool: Antigravity CLI (agy)
status: active
confidence: high
created: 2026-09-20
updated: 2026-12-22
tags: [antigravity, agy, hapi, integration]
---

## 先確認版本、登入與模型

- HAPI 的 agy flavor 是 remote mode，沒有本機 PTY 圖形介面。舊版每輪 spawn，後續常駐 stdin transport 見 #2248。應按使用中的 release 核對對應架構。
- 模型清單先用 `agy --output-format=json models` 查。新登入可用 `agy -p "reply only with OK"` 實測；`Please sign in to view available models` 是登入訊號。單條 `You are not logged into Antigravity` 可能只是啟動競態。
- 登入只影響共用同一個 home 的 runner。憑證位於 `~/.gemini/antigravity-cli`，不要讀出內容。HAPI runner 只顯示 `[agy-headless] Starting headless driver`、探測後 cleanup，hub 的 session 沒有 message，需分別查登入、模型探測與實際推論。OAuth 詳見 [agy 登入排查](agy-consumer-oauth-login.md)。
- 帶 effort 後綴的 model id 與 `--effort` 同用會報 `--model <id> conflicts with --effort=<level>`（agy 1.4.10 實測）。讀 result 的 `error`，失敗時 `response` 可能為空。使用 base model 加 `--effort` 可解析成對應的後綴 id。用 `agy -p /effort --output-format json` 讀 `command.data.available`，不要照通用 help 猜該模型支援值。
- HAPI #2244 將設定正規化成 base model + effort。固定版本清除 stale effort，自訂模型名不盲拆字尾，僅對至少兩個 catalog effort variants 的 family 合併選項。Config RPC 返回實際套用的 model/effort，並保留 enqueue-time snapshot。動態 catalog 選項不可拿靜態 allowlist 保存或回讀。
- 初始化要先回報 bootstrap 與安裝 lifecycle/kill，再等 catalog。冷 cache 探測與非 Codex runner 的 startup deadline 同為 15 秒，順序顛倒會先殺 wrapper。早送訊息留在 `ApiSessionClient.pendingMessages`，取消／重送先和該 buffer 協調，避免重複執行或漏取消。
- 症狀「Antigravity is not signed in. Sign in with the agy CLI」但瀏覽器登入已完成（2026-12-22，agy 1.6.1）：新版把登入寫進 `antigravity-oauth-token-unified`；無 keyring 服務的機器被 HAPI 清掉 `SSH_*` 後走 keyring→file fallback 讀舊 `antigravity-oauth-token`，該檔壞 JSON（多一個 `}`）就 `failed to unmarshal token`、`Silent sign-in failed`，`probeAgySignIn` 判 signed-out。HAPI 傳的 `GEMINI_FORCE_FILE_STORAGE=true` 在這個版本不夠；實測 `AGY_CLI_FORCE_FILE_TOKEN_STORAGE=1`（或保留 `SSH_CONNECTION`）才會載 unified token。驗證：`env -u SSH_CLIENT -u SSH_CONNECTION -u SSH_TTY AGY_CLI_FORCE_FILE_TOKEN_STORAGE=1 agy -p "reply only with OK"`。排查時看 `~/.gemini/antigravity-cli/log/acp-server-*.log`，strace 可確認實際開哪個 token 檔（不要讀出內容）。
- 症狀「HAPI agy session 只有 user 訊息、完全沒有 agent 輸出（stopped without replying）」：先在該機跑 `agy -p "reply only with OK"`。出現 `Authentication required` 就是 OAuth token 失效（2026-12 athena 實例：`antigravity-oauth-token` 只剩 14 bytes，agy 1.5.25）。HAPI 不會把登入錯誤顯示到 session，只能靠這個探測；修法是人工做瀏覽器 OAuth，Claude/Codex session 不受影響。

## 常駐 stream-json transport

未以真實推論驗證 active Stop。

- `agy --input-format stream-json --output-format stream-json` 接收逐行 `{event:"user",message:{content:prompt}}`。同 model/effort/permission 重用程序，init 採用的 UUID 不屬於 config key。
- `result` 結束 turn，process close 結束 transport。先 flush planner/sendChain、派 acknowledgement，再接下一輪。stdout/listeners 隸屬 process，各輪 acceptance/ack/model attribution 分開；舊 process 晚到的 close/error 不應清掉新回合。stderr soft-deny 可能在 result 之後，以 idle callback 接住去重，不阻塞下一輪。
- 設定變更先關 stdin 給 500ms EOF 退場，必要時終止 process tree。Stop 終止舊程序，下輪用 `--conversation` 恢復。收到 prose、tool、user_input 或 result 即表示 prompt 已接收；只有尚未接收才做有限重試。kill 與 queue wakeup 相撞時，dequeue 項目須在 kill 返回前 restore/ack。
- 空白輸入在原生 CLI 會 ERROR+exit1，寫入前先攔截並保全訊息。`/model` 等原生自答命令會 ERROR+exit2。無 `control_request`／`control_response`，不能靠串流切換設定。result 的 `num_turns`／usage／duration 是 session 累計值。

## MCP 與 ACP

- 原生 `agy mcp add/remove/list/enable/disable` 管理 stdio／HTTP。CLI 使用 `~/.gemini/config/mcp_config.json` 或 workspace 的 `.agents/mcp_config.json`。IDE 使用另一份 `~/.gemini/antigravity/mcp_config.json`。看到 `No MCP servers configured` 先查 CLI 的實際檔案。
- HAPI v0.37.3.4（main 62ac5581a，2026-12-09 讀原始碼）的 ACP launcher 會注入 HAPI MCP bridge，但 `enabledTools` 只開 `change_title`、`session_job`、`skill_lookup`（`cli/src/agy/utils/systemPrompt.ts` 的 `AGY_SAFE_HAPI_MCP_TOOLS`）。peer 工具（`list_peers`／`ping_peer`／`inspect_peer`／`spawn_peer`）、`link_pr`、`display_*` 刻意排除，原因是 agy 預設模式會不經確認自動執行 ACP 提供的 MCP 工具。ACP 失敗退回 legacy stream-json 時完全沒有 MCP。其他 flavor（claude、codex、copilot、cursor、dsh、grok、kimi、opencode、pi）呼叫 bridge 時沒傳 `enabledTools`，拿到完整工具。agy 若要跨 session 協調，走 shell CLI，路徑見 [HAPI 0.35 指令差異](../hapi/peer-cli-0-35-command-changes.md)。遠端不能用 TUI 的 `/mcp`，須預先設定 server 與 agy allow rule。
- agy#1450（ACP 提供的 MCP 不送 `session/request_permission`）在 agy 1.5.26 起已無法重現，`reject_once` 會擋下執行。HAPI 是否因此開放 peer 工具，以目前 `AGY_SAFE_HAPI_MCP_TOOLS` 與實際 relaunch 讀回為準。
- agy 的權限由原生 allow/deny `settings.json` 與 CLI mode 控制。沒有 allow rule 時可能自動拒絕；不能從其他 HAPI flavor 的 hook 行為推論 agy。
