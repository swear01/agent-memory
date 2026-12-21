---
title: HAPI 機群症狀對照：session 起不來、502、403、401、卡住與 PATH
scope: tools/hapi
project: hapi
status: active
created: 2026-12-21
updated: 2026-12-22
tags: [hapi, fleet, troubleshooting, macos, windows, oracle]
---

# HAPI 機群症狀對照

這些條目原本寫在 `hapi` skill 的 references，2026-12-21 移來。未註明日期的都是搬移時的內容，搬移時沒有重測。重啟、升級與禁令仍以 skill 為準。

| 機器 | 症狀 | 原因與做法 |
|---|---|---|
| Mac | Runner 在線，但新 session 以 `Unexpected` 結束 | LaunchAgent 的 soft `maxfiles` 太低；`launchctl print` 應為 65536。舊 session 保留舊上限，只封存受影響的 |
| 全部 | 部署後第一次開 Codex 回 HTTP 502（`codex ETIMEDOUT`） | 重試一次 |
| 全部 | 用 Python urllib 打公開 API 回 403 `error code: 1010` | 預設 User-Agent 被 edge 擋；改用類似 curl 的 User-Agent |
| oracle | SSH banner timeout、`Exceeded MaxStartups` | 多半是 RAM 和 swap 用完；看 `~/.local/log/memory-snapshot.log`。重置方式見 skill |
| swop | Claude 回 `Invalid API key`（401）或 `Credit balance is too low` | Claude 沒走訂閱入口，見 [訂閱入口](../anthropic/claude-subscription-launcher.md)；不要換 key 或改環境變數 |
| swop | Codex 沙箱跑不了任何指令：`orchestrator_helper_launch_failed ... (os error 3)` | npm 裝在 WinGet Node 目錄下，`codex-windows-sandbox-setup.exe` 完整路徑 274 字元，超過 260 就啟動不了。改裝到 `~\.npm-global`（168 字元），PATH 要排在 node 目錄前面；重啟 Runner，再重跑 `render-codex-quota` |
| swop | 用 SSH 跑 Codex 回 `timed out after 15000ms connecting runner pipe-in` | Windows OpenSSH（Session 0）的已知限制（openai/codex#37722），不是設定壞掉。沙箱要從 HAPI 或桌面測，不要用 SSH 判斷 |
| swop | 排程的 `LastTaskResult` 是 `0x800710E0` | 正常：Runner 已在跑，`IgnoreNew` 擋下重複啟動 |
| swop | 用 SSH 跑 winget 後找不到指令 | 不會建立 `WinGet\Links`；把套件目錄加到 User PATH。`codex` 只在 launcher 的 PATH 裡 |
| 全部 | 升級後 Codex 因帳號額度用完，無法做驗收 | 改開一個 Claude（haiku）測試 session，確認回覆後封存（2026-12-19 用過） |
| Mac | 重啟 Runner 後 Pi session 不見 | 2026-12-19 發生一次，與 Runner 收到 SIGTERM 同時，原因未查。重啟前先確認 Pi session 已閒置 |
| Linux | `ssh host 'command -v javac'` 找不到 | Java 在 `$HOME/.local/jdk-21`；PATH 要在 `.bashrc` 提早 return 之前設好，`$HOME/.local/bin` 排最前 |

# Grok Build CLI 取代 Cursor CLI 之後

- 帶 `--worktree` 或 `--add-dir` 的 HAPI Cursor session 會以 exit 2 失敗，直到 fork 收進 [上游 #2771](https://github.com/tiann/hapi/pull/2771)。
- 背景服務第一次啟動可能超過 15 秒；探測先加長等待，再判斷失敗。
- 尚未驗證：多台主機長期共用 `~/.grok`，以及它是否仍使用 `~/.cursor/acp-sessions`、`~/.cursor/ai-tracking` 兩個 SQLite 路徑。連結先保留。
- 登入與切換見 [協定能力對照](protocol-capability-versus-integration.md)。

# 改 HAPI hub、runner、web、CLI 時常見的回歸

- 對 remote、offline、read-only 或 `controlledByUser` session 擋下的操作，API 或 CLI 仍然放行。
- default、reset 或 `null` 只清了前端或只清了儲存狀態；第一次 render 顯示本機預設值，不是伺服器的值。
- 當機或重開機留下的 lock 被當成仍在使用。
- 新欄位漏掉 shared types、hub、web、CLI、keepalive 或 push 其中一處。

Related: [[supervisor-safe-operations]]、[[codex-model-catalog-allowlist]]
