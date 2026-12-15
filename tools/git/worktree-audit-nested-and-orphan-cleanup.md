---
title: "Agent 工作樹稽核應處理巢狀結構與孤立父儲存庫"
scope: "tools/git"
status: active
updated: 2026-12-16
---

## 巢狀、孤立與有未保存工作的工作樹

- 頂層沒有 `.git` 不代表不是 task 根目錄。檢查巢狀 repo 的 `.git` file／directory，以及 `git worktree list` 和 session 實際 cwd，避免把真正的工作樹誤作 `not_a_worktree`。
- 清理同前綴目錄前，將 `git worktree list --porcelain` 的絕對路徑與磁碟目錄交叉核對。用 `git rev-parse --path-format=absolute --git-common-dir` 分組，另查各組的 stash 和相依工作樹。獨立 wiki 可能有自己的主儲存庫和未提交的子工作樹。
- 遇到已合併但仍顯示未推送的分支，先核對遠端 PR 的合併紀錄。若本機 HEAD 與已合併來源的 `^{tree}` 相同，可證明兩者的追蹤檔案快照相同，仍須另查未追蹤檔和忽略的研究產物。若要保留原始 commit，先用 `git ls-remote --heads` 查同名分支，分歧時使用新備份名稱，推送後比對完整 SHA。
- `fatal: not a git repository` 可能是 worktree 的 `.git` 仍指向已搬走或刪除的主 repo。讀 `gitdir:` 確認；無法用主 repo 的 `git worktree remove` 時，仍須先盤點未保存資料與工作歸屬。
- Dirty、仍在使用或無法驗證的工作樹保留。Unity `Library/`、`Builds/` 與 .NET `bin/`、`obj/` 常占大部分空間，但這不代表工作樹可刪。分開核對 tracked、untracked 和可再生產物，能確認歸屬及再生方式的產物才按已授權範圍清理。
- 這筆歷史只支持稽核與分類方法，不能把匯出 patch 當成刪除 dirty worktree 的授權。原文見 `git show 9b2d556e370f3a71736d5dc0a63f3b1e1c8c3a0e:tools/git/worktree-audit-nested-and-orphan-cleanup.md`。

歷史驗證中的 worktree 曾被移除，分支仍在，但未提交修改已遺失。清理前先確認沒有使用中的驗證、狀態乾淨，並讀回可復原證據。當時只能重做，來源沒有重建成功證據。見 `git show 9b2d556e370f3a71736d5dc0a63f3b1e1c8c3a0e:tools/git/preserve-uncommitted-verification-worktree.md`。
