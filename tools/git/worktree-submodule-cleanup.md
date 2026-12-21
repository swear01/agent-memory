---
title: Git worktree 清理（submodule、分支刪除與稽核）
scope: tools/git
tool: git
tags: [git, worktree, submodule, cleanup, gh]
status: active
created: 2026-08-25
updated: 2026-12-22
---

# 含 submodule 的 worktree 無法普通移除

症狀：乾淨的 task worktree 執行普通 `git worktree remove <task-worktree>` 時失敗：

```text
fatal: working trees containing submodules cannot be moved or removed
```

即使已執行 `git submodule deinit -f -- <submodule>`、submodule working directory 已清空，某些 Git 版本仍會因 `<common-git-dir>/worktrees/<worktree-name>/modules` 的 cached repository 而拒絕。

## 非 force 的清理流程（已驗證）

1. 確認 superproject 與每個 submodule 都是 clean，並確認 exact worktree ownership。
2. 在 task worktree 執行 `git submodule deinit -f -- <submodule>`。
3. 把該 worktree metadata 下的 `modules` cache 搬到可回復、唯一命名的暫存目錄。
4. 執行普通 `git worktree remove <task-worktree>`。若失敗，立刻把 cache 搬回原位。
5. merge 後先讓乾淨的 local base checkout 執行 `git merge --ff-only <remote-base>`，再從該 base worktree 執行普通 `git branch -d <task-branch>`。
6. worktree 與 branch 都確認移除後，把暫存 cache 搬入使用者 Trash 保存。

整個流程不需要 `git worktree remove --force`、`git branch -D` 或 `rm -rf`。cache 是 deinitialized submodule repository，必要時也能從 remote 重新初始化。若 ownership、cleanliness 或 cache path 無法精確驗證，保留 worktree 並停止。

## 使用者核准的 --force 清理

使用者已決定：`personal-pr-workflow` 不禁止 `--force` 本身。確認 task commit 已在遠端合併、worktree 沒有未保存內容、submodule 沒有未推送工作且沒有程序使用後，可從主 checkout 執行：

```bash
git worktree remove --force <task-worktree>
git branch -d <merged-task-branch>
```

仍須保留 ownership、cleanliness 與 inactive 檢查。`--force` 只處理已驗證的子模組限制，不代表可以丟棄其他人的未保存工作。

## 已合併分支刪不掉：另一個 worktree 仍 checkout 它

症狀：在 task worktree 執行下列指令時失敗，錯誤為 `'main' is already used by worktree at <main-checkout>`。

```bash
gh pr merge <n> --merge --match-head-commit <sha> --delete-branch
```

做法：改到 main checkout 再執行。GitHub 端仍可能已經合併成功；先用 `gh pr view` 確認 `state=MERGED`，不要重送 merge。

遠端分支刪掉之後，本機 `git branch -d <feature>` 仍會失敗，若另一個 worktree 還 checkout 該分支：

```text
cannot delete branch '<feature>' used by worktree at <task-worktree>
```

正確順序：確認 GitHub 已合併 → 確認 task worktree 乾淨 → 普通 `git worktree remove` + `git worktree prune` → 在 main checkout 執行 `git branch -d <feature>`。若普通移除只因 submodule 被拒絕，依上一節處理；完成歸屬、乾淨狀態與無使用中程序檢查後才可用 `--force`。

## 有相依 PR 時先保留底層分支

- `git push origin --delete` 刪掉底層 PR 的 head branch 時，GitHub 不會自動改相依 PR 的 base，相依 PR 會直接關閉。
- 先把相依 PR 的 base 改到 main，確認仍開放且 diff 正確，再刪除底層分支。
- 已關閉的 PR 不能改 base，`gh pr edit --base main` 會回 `Cannot change the base branch of a closed pull request`。可用已合併的精確 head SHA 恢復原遠端分支，依序執行 `gh pr reopen`、`gh pr edit --base main`，確認 PR OPEN 且指向 main 後，再刪除暫時恢復的分支。
- 批次合併時，每個 PR 都要單獨確認 `state=MERGED`；失敗就停下。先改下一個 PR 的 base，最後才刪舊分支。
- 保留原 PR、head、review 與討論，並重新核對最新 head 的 CI 和合併條件。

## 稽核 worktree：先處理巢狀與孤立結構

- 頂層沒有 `.git` 不代表不是 task 根目錄。檢查巢狀 repo 的 `.git` file／directory、`git worktree list` 與 session 實際 cwd，避免把真正的工作樹誤判為 `not_a_worktree`。
- 清理同前綴目錄前，將 `git worktree list --porcelain` 的絕對路徑與磁碟目錄交叉核對。用 `git rev-parse --path-format=absolute --git-common-dir` 分組，並查各組的 stash 與相依工作樹。獨立 wiki 可能有自己的主儲存庫與未提交的子工作樹。
- 已合併但仍顯示未推送的分支：先核對遠端 PR 的合併紀錄。若本機 HEAD 與已合併來源的 `^{tree}` 相同，兩者的追蹤檔案快照相同，但仍須另查未追蹤檔與忽略的研究產物。要保留原始 commit 時，先用 `git ls-remote --heads` 查同名分支；分歧時改用新的備份名稱，推送後比對完整 SHA。
- `fatal: not a git repository` 可能代表 worktree 的 `.git` 仍指向已搬走或刪除的主 repo。讀 `gitdir:` 確認。無法用主 repo 的 `git worktree remove` 時，仍須先盤點未保存資料與工作歸屬。
- Dirty、仍在使用或無法驗證的工作樹保留。Unity `Library/`、`Builds/` 與 .NET `bin/`、`obj/` 常占大部分空間，但這不代表工作樹可刪。分開核對 tracked、untracked 與可再生產物，只清理歸屬與再生方式已確認、且在授權範圍內的產物。
- 匯出的 patch 不能當成刪除 dirty worktree 的授權。
- 歷史上曾發生 worktree 被移除後，未提交修改遺失、分支仍在的情況。清理前先確認沒有使用中的驗證、狀態乾淨，並讀回可復原的證據（此步驟未驗證）。

## 新建 sparse worktree 的 empty index

`git worktree add --no-checkout` 後直接 `git sparse-checkout set --cone ...`，新 worktree 的 index 仍為空，`git status` 會列出整棵 tree 的 staged deletions。這不是可忽略的正常 sparse 狀態。

僅在確認是自己剛建立、尚無任何使用者或 worker 修改的 worktree 後，執行 `git read-tree -mu HEAD` 初始化 index 與 checkout，再確認 porcelain 為空才派工。既有或來源不明的 dirty worktree 不可套用這個修復；先保留工作並診斷。
