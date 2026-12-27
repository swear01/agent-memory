---
title: 批次清理 git worktree：被忽略的檔案會一起刪、新舊誤判、「不在遠端」誤判與稽核陷阱
scope: tools/git
tags: [git, worktree, cleanup, bulk, nfs, node_modules, du]
status: active
updated: 2026-12-28
---

子模組、分支刪除與單一 worktree 的問題見 [worktree-submodule-cleanup](worktree-submodule-cleanup.md)。

## 判斷能不能移除

- 不加 `--force` 的 `git worktree remove` 也會直接刪掉被忽略的檔案，實驗結果常在裡面。先看 `git status --porcelain --ignored`。
- `git for-each-ref --contains HEAD refs/heads refs/remotes` 沒有結果（detached HEAD 沒有分支指到）或有 `locked` 時要保留。
- 共用 NFS home 要查每台主機上的 cwd、執行檔、命令列、開啟的檔案，不能只查本機。
- **判斷新舊要讀 reflog 內容裡的時間，不要看 reflog 檔的 mtime**；那曾在同一秒全部被更新。

## 「幾千個 commit 不在遠端」可能是誤判

一個 fork 顯示 3589 個，其中 3441 個是上游別人已刪的分支，自己真正沒保存的約 16 個。比對自己的 fork 而不只上游，用作者篩一次，再逐分支查 PR 是否已 squash merge。要備份的分支若和遠端同名分支分歧，推到 `backup/<日期>/<原名>`。

## 稽核時的陷阱

- 在稽核目錄裡執行 Python 一律用 `python3 -I`。目錄裡若有 `inspect.py`，標準庫會載入並**執行**它；一份舊清單因此被清空。

## 能省多少，怎麼量

- 大小常集中在可重建的 `node_modules` 和建置快取。先只清閒置 worktree 的快取，commit 和修改都不受影響。
- 用 `df` 回報，不要加總 `du`：帳面清掉 70 GB，Mac 磁碟只多約 10 GB。
- 不要逐檔 `lstat` 幾十份 `node_modules`，用原生 `du`，每完成一項就寫一筆。中止等待量測的 agent 不等於中止量測程序，要另外對 PID 送 SIGTERM。

私人細節：私人庫 `machines/oracle/disk-cleanup.md`
