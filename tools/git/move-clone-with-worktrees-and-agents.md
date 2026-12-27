---
title: 搬移有多個 worktree 的 clone，而且還有 agent session 開在裡面
scope: tools/git
status: active
updated: 2026-12-28
tags: [git-worktree, agent-session, hapi, claude-code, migration]
---

# 搬移有多個 worktree、還有 agent 在用的 clone

- `git worktree repair` 印的 `repair: gitdir incorrect: …` 是正在修的項目，不是失敗。
- **搬完先在新路徑重開 session，再請它改自己寫死舊路徑的腳本**，最後才刪舊的空資料夾。
- 會自動建立 worktree 的排程，要在下次執行前修好。

## 重開 session 的順序不能反

工作目錄被搬走後，Claude Code 的 shell 完全不能用：`Working directory "…" no longer exists, so shell commands cannot run until it is restored`。重建舊資料夾能恢復 shell，但又把要清掉的路徑弄回來。

HAPI session 可以在新資料夾以同一個 session ID 重開，見 [改 session 資料夾](../hapi/session-change-folder.md)。先用測試 session 試過。重開會結束該 session 底下的子程序，長工作要先移到獨立的 systemd 單元。Claude 的對話紀錄資料夾依工作目錄命名，重開前確認新路徑讀得到。
