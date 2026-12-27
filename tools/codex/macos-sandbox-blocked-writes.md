---
title: macOS 上 Codex 沙箱造成的錯誤：heredoc、worktree 提交、Playwright 瀏覽器起不來
scope: tools/codex
status: active
updated: 2026-12-28
tags: [codex, sandbox, macos, zsh, heredoc, git-worktree, playwright]
---

- `can't create temp file for here document`：派工時在 prompt 先寫明不要用 heredoc、改 `python3 -B -c`，否則每個唯讀 session 都會撞一次。
- worktree 的 `index.lock` 建不起來：派工前把主 repo 的 `.git` 加進可寫範圍。否則在可寫目錄建同基底的 clone 提交，逐檔比對後用 [bundle](../git/fetch-timeout-fallbacks.md) 交回。
- `error: Could not acquire lock`（`~/.cache/uv/`）：設 `UV_CACHE_DIR=<可寫目錄>/uv`。
- `SQLITE_CANTOPEN`（本機索引工具）見 [索引與 writable_roots](sandbox-local-index-writable-roots.md)。

## 在沙箱內測網頁（Chromium、Firefox、WebKit 都起不來）

- 由沙箱外的程序先開一個 Chromium browser server，把連線方式寫進交代，Codex 連上去開自己的 context，測完只關自己的 context。這樣能取得真實截圖與版面數值。
- Chromium 改用單程序模式也曾能載入頁面（紀錄沒寫參數，應是 `--single-process`）。
- 退而用 jsdom 只能測按鈕流程、存檔、跨分頁邏輯；測不到排版、Worker、WebGPU、console，報告要寫明沒有驗證。
