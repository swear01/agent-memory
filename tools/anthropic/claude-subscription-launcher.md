---
title: Claude Code 訂閱 wrapper：更新後 `Permission denied`（exit 126）、入口被改寫、Windows 繞過
scope: tools/anthropic
status: active
updated: 2026-12-28
---

前提：shell 裡有別的程式要用的 `ANTHROPIC_API_KEY`，Claude Code 會優先採用它（`Credit balance is too low`，或 `claude auth status` 顯示 `authMethod: api_key`）。所以 PATH 前面放了一個 wrapper，用 `env -u` 去掉 `ANTHROPIC_API_KEY`、`ANTHROPIC_AUTH_TOKEN`、`ANTHROPIC_BASE_URL` 再啟動 `~/.local/lib/claude-code`。這個路徑是連結，指向真正的執行檔（npm 安裝時是 `$(npm root -g)/@anthropic-ai/claude-code/bin/claude.exe`）。還沒登入時跑 `claude auth login --claudeai`；遠端用 `ssh -t`。

## 更新後 wrapper 失效

- npm 更新會重寫 `$(npm prefix -g)/bin/claude`；native installer 可能另裝一份並移除 npm 套件。更新後把該連結接回 wrapper，再跑 `claude --version` 和 `claude auth status`。
- 用 npm 安裝就用 `npm install -g @anthropic-ai/claude-code@latest` 更新。遇到 `EEXIST …/bin/claude` 且確認只是連結被改過，可加 `--force`。
- **`claude` 突然全部失敗，`env: …/.local/lib/claude-code: Permission denied`、exit 126。** 不是 wrapper 壞掉，而是背景自動更新沒做完，套件裡只剩不能執行的空殼。看 npm 的 debug log 和套件目錄的時間確認。一次實例約 35 分鐘後更新器自己重試成功；急用時可重跑上面的 npm 安裝（未驗證）。有固定時間、不能失敗的工作，事前跑一次 `claude --version`。
- `Multiple installations found` 可能只因 wrapper 和 npm 套件並存。先看 symlink 指到哪個 binary，不要直接移除。
- 不自動更新時，查 `DISABLE_UPDATES`、`DISABLE_AUTOUPDATER` 和 `~/.claude.json` 的 `autoUpdates`。
- 多台主機共用同一份 npm 安裝時，不要同時更新。

## Windows

某些上層工具會直接找 `~\.local\bin\claude.exe`，也無法啟動 `.cmd`，所以 `claude.cmd` wrapper 會被繞過。入口要做成 `.exe`。

私人細節：私人庫 `tools/anthropic/claude-subscription-launcher.md`
