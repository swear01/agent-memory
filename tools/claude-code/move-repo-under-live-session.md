---
title: 搬移正在使用的 repo：Claude Code session 會失去 shell，排隊的工作稍後才壞
scope: tools/claude-code
status: active
updated: 2026-12-28
tags: [claude-code, worktree, cwd, migration]
---

- repo 搬走後，原 session 的 Bash 都失敗：`Working directory "…" no longer exists, so shell commands cannot run until it is restored`。指令開頭先 `cd` 到別處也沒有用；用絕對路徑的檔案工具仍可用。
- 在新位置重開 session，對話可以保留（紀錄改放到新路徑對應的 `~/.claude/projects/` 資料夾）。該 session 底下等待用的背景 shell 會跟著結束，重開後要補上；獨立的 systemd 單位不受影響。
- 搬之前請每個 session 停在安全點並回報。最容易漏的是排隊中的工作：可能幾小時後才對 worktree 執行 git，先改成用凍結的程式副本。
