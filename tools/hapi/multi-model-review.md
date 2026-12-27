---
title: 用 HAPI 派多個模型做程式審查：各 agent 的權限值與回收結果
scope: tools/hapi
tool: hapi spawn-peer
status: active
updated: 2026-12-28
tags: [hapi, review, codex, claude, agy, gemini, cursor, grok, dsh, pi, deepseek, permission-mode]
---

# 用 HAPI 派多個模型做程式審查

## 權限模式：明確指定

審查 session 要明確傳 `--permission-mode`。省略時 Claude 是 `default`（Manual），會停在工具核准。多個 session 可開在同一資料夾。

可無人看管執行的值（取自 `hapi` binary 字串）：

| agent | 值 | 備註 |
|---|---|---|
| claude | `auto` | |
| codex | `yolo` | `read-only` 連審查結果檔都寫不了；較保守用 `autoReview` |
| agy（Gemini） | `always-proceed` | 另一個是 `request-review` |
| cursor | `yolo` | |
| grok | `bypassPermissions` | 傳 `yolo` 會被拒（bad_args），claude、agy 也一樣。upstream 後來讓 `yolo` 自動轉成各 agent 的模式；較舊版本用原生名稱 |
| opencode | `yolo` | |
| dsh（DeepSeek） | 無 | 只接受 `read-only`／`default`（`auto`、`safe-yolo` 都被拒）；只支援 remote mode |
| pi | `yolo` | `auto` 被拒（`not supported by pi`）。省略時曾被 Claude auto 分類器擋成「Undermining Oversight」 |

- 開完立刻確認 `permissionMode`。要求改變時，檢查所有執行中的 session，不是只改新開的；用 `hapi set-mode <exact-session-id> <mode>` 修正。
- 卡在核准的處理見 [權限模式與卡住的核准](spawn-permission-mode-stuck.md)。

## 沒有輸出就停止

- CLI 沒登入時 session 會無聲結束（`session_ended`）。派工前先叫它回一行 OK。
- agy 的 OAuth token 檔被清空時也是這樣，要在該機互動式執行 `agy` 重新登入。
- `opencode is not installed or is not on PATH`：DeepSeek 可改用 `agent: pi`，模型帶 provider 前綴。

## 收結果

- 在 session 裡用 MCP `spawn_peer`，`waitForReply: true` 後結束這一輪，回覆會以新訊息送回。在 shell 裡用 `hapi spawn-peer`，再查 `hapi inspect-peer <id>`。
- pi 的回覆行為見 [Pi 結束訊號](pi-turn-completion-signals.md)。
- 收完結果就封存自己開的 reviewer，做法見 [peer CLI 對照](peer-cli-0-35-command-changes.md)。
- zsh 的 `set -- $s` 不分詞；從 JSON 取 ID 用 `bash -c` 搭配 `read ... < <(python3 ...)`。

私人細節：用 `qmd.sh --private` 搜尋「HAPI 產品偏好」。
