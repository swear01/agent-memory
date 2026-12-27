---
title: HAPI 0.35 起的 peer 指令對照：哪些 CLI 還在、archive 怎麼做
scope: tools/hapi
tool: hapi
status: active
confidence: high
created: 2026-11-18
updated: 2026-12-28
tags: [hapi, spawn-peer, ping-peer, inspect-peer, archive-peer, stop-peer, wait-peer, abort-peer, delete-peer, unknown-command, skills]
---

# HAPI 0.35 peer 指令對照

舊腳本或 skill 若引用下列指令而得到 `Unknown command`，照右欄改。有些只存在於 fork 的 0.30 版。

| 指令 | 0.35 |
|---|---|
| `hapi spawn-peer` | 還在，只是 `hapi --help` 沒列。沒有 `--remit-id`；`--permission-mode` 要[明確傳](spawn-permission-mode-stuck.md)。在 session 內優先用 MCP `spawn_peer`。 |
| `hapi ping-peer` | 還在。inactive session 會被拒（exit 5），加 `--wake` 才會 resume；有 `--delivery-mode auto/queue/steer`。 |
| `hapi inspect-peer`、`hapi set-mode` | 還在。0.35.0.1 的 `inspect-peer` 沒有 `--json`，會回 `unexpected flag: --json`；要結構化資料就打 `GET /api/sessions/:id`。 |
| `hapi wait-peer` | 沒有。在 session 內用 MCP `spawn_peer`／`ping_peer` 帶 `waitForReply: true`，然後結束這一輪；在 shell 裡查 `hapi inspect-peer <id>`。 |
| `hapi archive-peer` | 沒有。呼叫 `POST /api/sessions/<id>/archive`。只接受 active session，inactive 回 `Session is inactive`。 |
| `hapi delete-peer` | 沒有。inactive 紀錄用 `DELETE /api/sessions/<id>`。 |
| `hapi stop-peer` | 沒有替代品。runner `stop-session` 會順便 archive，不是 process-only stop。 |
| `hapi abort-peer` | 沒有 CLI 替代品，從 Web UI 中斷這一輪。 |

## 封存後怎麼確認

- 讀回 `lifecycle: archived`；只有 `active=false` 不算，可能是 runner 斷線。見 [runner 程序查證](supervisor-safe-operations.md)。
- 從 session 內呼叫 API 時，用環境裡的 `CLI_API_TOKEN` 認證（runner 會傳給子程序），不要印出來。
- 回 403 `error code: 1010` 時見 [hub 唯讀 API](hub-read-only-api.md)。

## 查用法的指令可能直接啟動東西

- `hapi agy --help` 沒有印說明，而是開了一個空的 Antigravity session。後面接 `| head` 時兩邊互等，呼叫它的 session 卡了約 11 小時；結束那個程序後恢復。其他 agent 名稱是否相同未驗證。
- `hapi hub --help` 與 `hapi hub status` 會啟動 Hub（0.36.7.1 與 2026-12-20 各遇過）。找 Hub 的位置看 runner 的 `HAPI_API_URL`。誤啟動後停掉該程序，確認 3006 埠沒有殘留。
- 查用法用 `hapi --help` 或讀原始碼。`hapi <子指令> --help` 一律加 `timeout`；測試啟動時指定隔離的 `HAPI_HOME` 與 loopback port。

## 指令表與實際版本不一致

先用 `hapi --version` 核對。啟動 agent 時，某些版本的安裝器會把帶 `.hapi-managed` 的 skill 目錄更新成內建版本，內容可能比 CLI 舊。核對該 agent 實際載入的 skill 路徑／symlink，再決定要移走哪一份，不要覆寫自管的 skill。因此連 session 都開不起來時，見 [內建 skill 衝突](builtin-skill-conflicts-with-synced-link.md)。

私人細節：用 `qmd.sh --private` 搜尋「HAPI Runner 各機特例」。
