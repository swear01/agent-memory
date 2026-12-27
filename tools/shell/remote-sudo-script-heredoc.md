---
title: heredoc 的後半段在本機執行，或報 can't create temp file for here document
scope: tools/shell
status: active
updated: 2026-12-28
tags: [ssh, heredoc, quoting, sandbox]
---

# heredoc 的兩種意外失敗

- **經 ssh 的巢狀 heredoc 終止符寫錯，後半段會在本機執行。** 徵兆是 `here-document … delimited by end-of-file (wanted …)`，接著 `EOF: command not found`。先查本機被改了什麼並清掉，再重跑。
- **唯讀 sandbox 裡 heredoc 報 `can't create temp file for here document: operation not permitted`。** zsh 要先寫暫存檔，被 sandbox 擋下，Python 本身沒問題。改用 `python3 -B -c '…'`，見 [Codex 沙箱擋寫入](../codex/macos-sandbox-blocked-writes.md)。
