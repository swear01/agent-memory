---
title: 用 HAPI 派多個模型做程式審查
scope: tools/hapi
tool: hapi spawn-peer
status: active
updated: 2026-12-20
tags: [hapi, review, codex, claude, agy, gemini, cursor, grok, dsh, pi, deepseek, permission-mode]
---

# 用 HAPI 派多個模型做程式審查

2026-10-29 在 CULS-fast PR 上用 HAPI 派 Codex、Claude、Gemini（agy）、OpenCode、Cursor、Grok、DeepSeek（dsh）做靜態審查。

## 權限模式：明確指定，Claude 審查用 Auto

2026-10-29 使用者曾要求無人看管的審查開高權限。2026-11-06 再次明確要求 Claude Code 新 session 開 Auto，因此 Claude 審查也依 [[session-permission-preference]] 明確傳 `--permission-mode auto`；這取代先前 Claude 的高權限例外。多個 session 可開在同一資料夾。

`--permission-mode` 合法值（取自 `hapi` binary 字串）：

| agent | 高權限值 | 備註 |
|---|---|---|
| claude | `auto` | 使用者 2026-11-06 確認；省略時是 `default`（Manual） |
| codex | `yolo` | `read-only` 連 FINDINGS.md 都寫不了 |
| agy（Gemini） | `always-proceed` | 另一個是 `request-review` |
| cursor | `yolo` | |
| grok | `bypassPermissions` | 明確傳 `yolo` 會被拒（bad_args），claude、agy 也一樣；[#3025](https://github.com/tiann/hapi/pull/3025) 讓 `yolo` 自動轉成各 agent 的模式，2026-12-21 開 PR，裝到含此修正的版本前仍用原生名稱 |
| opencode | `yolo` | |
| dsh（DeepSeek） | 無 | 只接受 `read-only`／`default`（`auto`、`safe-yolo` 都被拒）；只支援 remote mode |
| pi | `yolo` | 2026-12-14 實測：`yolo` 開成功，`auto` 被拒（`not supported by pi`）；省略模式會被 Claude auto 分類器擋成「Undermining Oversight」，所以 pi 一律明確帶 `yolo` |

教訓：使用者提高權限要求後，只改了新開的 session，先前用 `read-only`（Codex）和 `default`（Claude）開的兩個繼續跑了幾小時、零產出，使用者很不滿。要求一改，就檢查所有執行中的 session（`spawn_*.json` 的 `session.permissionMode` 或 `hapi inspect-peer`），模式不對先用支援的 `hapi set-mode <exact-session-id> <mode>` 修正；不支援時才按 session-control 的清理與重開流程處理。只操作本次自己建立或使用者精確指定的 session。開完立刻確認 `permissionMode`。

## DeepSeek 一律用 V4.1 Flash（使用者偏好）

2026-12-20 使用者明確要求：之後找 DeepSeek（審查或任何呼叫）都用 **V4.1 Flash**，不要用 `deepseek-pro`（V4 Pro）。
- 本機 gateway（127.0.0.1:35001，`providers["opencode-go"]`）的模型 ID 是 `deepseek-flash`；pi 是 `opencode-go/deepseek-flash`。
- 起因：HW6 審查用了 `deepseek-pro`，跑了 23 分鐘，使用者說「你要用 v4.1 flash 笨笨」。

## 登入狀態（2026-10-29）

- agy 只在 Mac（swairM5）登入；mazu、cthulhu、zeus 沒有。
- cursor-agent：2026-11-17 起各機已重新登入並驗證（舊 token 失效時 spawn 會回 HTTP 502；重登見 cursor-login-nfs-shared-device-flow）。
- grok 只裝在 Mac 且未登入（`grok login`）。
- dsh 在 mazu 沒有 `DEEPSEEK_API_KEY`（`dsh --profile headless` 回 MISSING_CREDENTIAL）。使用者 2026-10-30 決定不用 dsh；DeepSeek 改用 OpenCode：`--agent opencode --model deepseek/deepseek-v4-pro --permission-mode yolo`（Mac 與 mazu 的 opencode 都已綁好 DeepSeek）。
- **DeepSeek 首選 pi**：2026-12-06 在 athena 和 swairM5 用 `agent: opencode` spawn，都回 `opencode is not installed or is not on PATH`。改用 `agent: pi`、`model: opencode-go/deepseek-flash`（DeepSeek V4.1 Flash），在 athena 成功跑完只讀分析，回報的模型是 `deepseek-flash`（provider `opencode-go`）。pi peer 結束一輪時不會回傳 reply，`waitForReply` 沒有作用，要用 `inspect_peer` 檢查 `thinking: false` 和最後一則訊息。
- agy：2026-12-06 swairM5 正常（Gemini 4 Neon）。athena 的 OAuth token 檔被清空，連續 5 個 session 都沒有任何輸出就停止，要在 athena 上互動式執行 `agy` 重新登入，見 `tools/antigravity/`。spawn agy 前先叫它回一行 OK 做冒煙測試。
- CLI 沒登入時 HAPI session 會無聲結束（`session_ended`）；先用 headless 一行指令測試。

## 操作細節

HAPI 0.35 的做法（指令對照見 [[peer-cli-0-35-command-changes]]）：

- 在 session 裡用 MCP `spawn_peer`（明確帶 `agent`、`permissionMode`），`waitForReply: true` 後結束這一輪，回覆會以新訊息送回。在 shell 裡則用 `hapi spawn-peer`，再輪詢 `hapi inspect-peer <id> --json`。
- 收完結果就 archive 自己開的 reviewer：`hapi-session-control` skill 的 `scripts/archive-peer.py <id> ...`，結果是 `archived`／`already_inactive` 才算收掉。0.35 沒有 `hapi archive-peer`（回 Unknown command）。
- zsh 的 `set -- $s` 不分詞；從 JSON 取 ID 用 `bash -c` 搭配 `read ... < <(python3 ...)`。
- 0.30.x 的舊經驗：`spawn-peer` 偶爾卡十幾分鐘，用 `timeout 180` 包起來並帶新的 `--remit-id` 重試；`wait-peer` 會 ECONNRESET，要在迴圈裡重試。0.35 已沒有 `--remit-id` 和 `wait-peer`。

## 各模型的審查品質（這一次）

- Codex（gpt-6.1-sol，high）：6 條全是真問題，含 2 條 PR 引入的記憶體預算錯誤，附具體數字的失敗情境。
- Claude：2 條真問題（`rs -K 1` 越界、`rsz` 的 `-z` 沒作用），並列出檢查過、確認乾淨的地方，對判斷很有用。
- Gemini（agy）與 GitHub Gemini bot：critical/high 多為誤報（宣稱編譯錯誤、lambda 抓錯變數、越界），需逐條對照原始碼。
- 所有發現都要自己對照最新 head 驗證後再交給修正的人。
