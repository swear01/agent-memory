---
title: 同一台機器上，把 HAPI session 換到另一個資料夾（不停 hub）
scope: tools/hapi
status: verified
created: 2026-12-28
updated: 2026-12-28
tags: [hapi, session, cwd, resume, metadata, claude, codex, agy]
---

# 同一台機器上，把 HAPI session 換到另一個資料夾

**適用：** repo 或 worktree 搬了位置，session 的 cwd 已失效或即將刪除。症狀：session 裡每個 shell 指令都因 cwd 不存在而失敗。換機器見 [搬 session](session-machine-migration.md)。

**結果：** session ID、模型和權限模式不變。Claude、Codex、agy 都能在新資料夾重開；Claude 和 agy 也確認記得先前對話，Codex 只核對到接回同一個 thread。

1. 確認 session 閒置：封存會結束它的子程序。detached 的 `hapi job` 不受影響，但它的 cwd 仍是舊資料夾，要從新位置重建。
2. 封存 session。Claude 再把 `~/.claude/projects/<舊 cwd slug>/<claudeSessionId>.jsonl` 和同名資料夾複製到新 slug（非英數字元換成 `-`）。Codex、agy 不用搬檔。
3. session 為 inactive 時，連 Socket.IO 的 `/cli` namespace（auth：`token`、`clientType: "session-scoped"`、`sessionId`），送 `update-metadata {sid, expectedVersion, metadata}`，只改 `metadata.path`。先送 `expectedVersion: -1`：hub 會回 `version-mismatch`，附上目前版本和完整 metadata，改好 path 再用該版本送一次。REST 沒有改 path 的端點。
4. `POST /api/sessions/<id>/reopen`，body 為 `{}`。請 session 跑 `pwd` 並說出重開前在做什麼，確認對話有接上。
5. 已封存、不需重開的 session 也做第 2、3 步，否則以後會指向不存在的資料夾。
6. 刪舊資料夾前，確認沒有程序的 cwd（`/proc/*/cwd`）在裡面，也沒有 worktree 連著它。
