---
title: HAPI Session 命名：原生名稱、觸發與 Hub 同步
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, title, session-name, codex, cursor, pi, opencode, agy]
---

先接原生標題，不要在 prompt 裡要求模型呼叫 `change_title`。手動名稱優先。

## 各 agent 的原生標題從哪裡來（2026-07～08 查證）

| agent | 來源 | 查證版本 |
|---|---|---|
| Cursor | ACP 主動送 `session_info_update`，讀 `update.title`；同值也寫在 `~/.cursor/acp-sessions/<id>/meta.json` | cursor-agent 2026.07.09 實測 |
| OpenCode、Kimi | 自己會產生標題，但當時不送 `session_info_update`；每輪結束後用 ACP `session/list` 讀 | 讀原始碼 |
| Pi | 啟動與 resume 讀 `get_state` 的 `sessionName`；中途改名會送 `session_info_changed`（欄位 `name`） | Pi 0.84.1 |
| Antigravity | `~/.gemini/antigravity-cli/conversation_summaries.db` 的 `conversation_summaries.title`，以 `conversation_id` 查 | agy 1.1.11，本機檔案，不是公開介面 |

- `session/list` 不要放在回合結束的必經路徑上：預設 timeout 120 秒，`await` 它可能讓模型答完後仍卡在忙碌。改成不等待，timeout 降到 5 秒。
- 過濾空字串、重複值和 `Untitled`、`New session - <時間>` 這類占位名稱。agy 的 `title` 可能是空的，要延後重讀；`preview` 不是標題。

## Codex remote（歷史案例，Codex 0.153.0）

- Codex 在實際 `sqlite_home` 讀到 `threads.name=NULL`，`title` 是第一個 prompt，不是 HAPI 漏讀。先比對部署的 tag、rollout 與該主機的 DB 路徑。
- TUI 以 temporary thread 生成名稱再 set；headless app-server 不會自動套用。#1771 在隔離 runtime 驗證：remote 接 `thread/name/updated` 與 start/resume/fork 回傳名，local 輪詢 `thread/read`；第一個工作完成後仍無名，用 ephemeral、read-only、停用工具/MCP/plugins/hooks 的生成 call 再 `thread/name/set`。這是分支測試，不是現行協定保證。
- thread 尚未持久化時跨 app-server `readThread` 可回 `thread not loaded`。先用 start/resume 的結果，跨程式查證在主 thread 有實際一輪後做。生成總 deadline 包含 initialize 到 set 全程，最後關掉臨時 client 與 poller。

## Pi 名稱沒有同步

Pi 不會自己取名，要裝會呼叫 `pi.setSessionName()` 的 extension。2026-08-11 在 pi 0.84.1、`@nicknisi/pi-session-name` 0.1.7 看到完整的鏈：`agent_settled` → extension 用 LLM 取名 → `session_info_changed` → Hub 的 `metadata.summary.text`。

- **名字要等整輪結束才出現。** `agent_settled` 在整個 run（含工具呼叫、重試、壓縮）結束後才送出；裝 extension 之前就開著的 session 不會有名字。
- **標題變成「名字 — 資料夾」**：這個 extension 預設還會送 terminal title。在 `~/.pi/agent/configs/session-name.json` 設 `"setTitle": false`。`"autoName": "llm"` 用模型取名；`"heuristic"` 取第一句，不呼叫模型。
- RPC 模式不解析 `/name`，從網頁送出只會變成一般訊息。
