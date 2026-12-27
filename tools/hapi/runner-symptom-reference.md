---
title: HAPI Runner 症狀對照：session 以 Unexpected 結束、502、403、401 與 Windows 沙箱
scope: tools/hapi
project: hapi
status: active
created: 2026-12-21
updated: 2026-12-28
tags: [hapi, runner, troubleshooting, macos, windows, codex, winget, pm2]
---

# HAPI Runner 症狀對照

| 系統 | 症狀 | 原因與做法 |
|---|---|---|
| macOS | Runner 在線，但新 session 以 `Unexpected` 結束 | LaunchAgent 的 soft `maxfiles` 太低。調高（例如 65536），用 `launchctl print` 確認。舊 session 保留舊上限，只封存受影響的 |
| macOS | Runner 正常，agent 卻說沒有 API key | launchd 不讀 `.zshrc`。把設定加進產生 runner 環境檔的腳本；只改環境檔會在下次更新時被覆寫 |
| 全部 | 部署後第一次開 Codex 回 HTTP 502（`codex ETIMEDOUT`） | 重試一次 |
| 全部 | 打 API 回 403 `error code: 1010` | Python 的預設 User-Agent 被 edge 擋，見 [hub 唯讀 API](hub-read-only-api.md) |
| 全部 | Codex 選單缺新模型，但 `~/.codex/models_cache.json` 裡有 | 快取可能是另一份較新的 Codex（如桌面 App）寫的。用 runner 的 PATH 查 `codex --version`，更新那一份再重啟 runner |
| 全部 | 開 session 回 500 `RPC handler not registered: <machine id>:…`，機器卻看得到 | 該機 runner 已死或正在互殺，Hub 上只剩 session 子程序的連線。查 runner PID |
| PM2 | `runnerState` 是 `shutting-down`、PID 一直換 | wrapper 用了 `hapi runner start`，它會先停掉現有 runner。改用前景的 `hapi runner start-sync` |
| PM2 | bash wrapper 回 `SyntaxError: Unexpected token 'export'` | PM2 把腳本當成 Node.js 載入；設定加 `interpreter: '/bin/bash'` |
| npm 安裝 | 開 Claude 回 `ENOEXEC ... posix_spawn '.../bin/claude'` | 該檔只是文字 stub（`claude native binary not installed`）。用 `file` 確認，再重裝套件 |
| npm 安裝 | 開 Codex 立刻 exit 1：`Missing optional dependency @openai/codex-<平台>` | 重裝 `@openai/codex` |
| Windows | Claude 回 `Invalid API key`（401）或 `Credit balance is too low` | Claude 走了 API key 而不是訂閱登入；查啟動入口，不要先換 key |
| Windows | Codex 沙箱跑不了任何指令：`orchestrator_helper_launch_failed ... (os error 3)` | npm 裝在 WinGet 的 Node 目錄下，`codex-windows-sandbox-setup.exe` 完整路徑超過 260 字元。改裝到短路徑（如 `~\.npm-global`），PATH 排在 node 目錄前面，再重啟 Runner |
| Windows | 用 SSH 跑 Codex 回 `timed out after 15000ms connecting runner pipe-in` | OpenSSH 在 Session 0 的已知限制（openai/codex#37722），不是設定壞掉。沙箱要從 HAPI 或桌面測 |
| Windows | 排程的 `LastTaskResult` 是 `0x800710E0` | 正常：Runner 已在跑，`IgnoreNew` 擋下重複啟動 |
| Windows | 用 SSH 跑 winget 後找不到指令 | 不會建立 `WinGet\Links`；把套件目錄加到 User PATH |

- 重啟 Runner 前先確認 Pi session 已閒置：曾有兩次停掉 Runner 時，執行中的 Pi session 同時消失或被封存，原因未查。
- 測試用 hub 的假故障見 [在正式 runner 旁邊測試](test-beside-live-runner.md)。
- 帶 `--worktree` 或 `--add-dir` 的 HAPI Cursor session 在 Grok Build CLI 取代 Cursor CLI 後會以 exit 2 失敗，需要[上游 #2771](https://github.com/tiann/hapi/pull/2771)。其餘見 [Grok unified CLI 相容性](grok-unified-cli-acp-compat.md)。

相關：[Runner 重啟與升級](supervisor-safe-operations.md)、[Codex 模型清單](codex-model-catalog-allowlist.md)。

私人細節：用 `qmd.sh --private` 搜尋「Runner 症狀」。
