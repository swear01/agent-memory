---
title: 清理已合併的分支：gh 會一併移除 worktree、相依 PR 被關閉後怎麼救回、避免刪到新推的提交
scope: tools/git
status: active
updated: 2026-12-28
tags: [git, gh, branch, worktree, stacked-pr, force-with-lease]
---

# 清理已合併的分支

- 刪除時用 `--force-with-lease=refs/heads/<branch>:<verified-sha>`，避免刪掉核對後新推的提交，刪後重查遠端。合併時可用 `gh pr merge --match-head-commit <sha> --delete-branch`。
- `gh pr merge --delete-branch` 在 task worktree 裡回 `'main' is already used by worktree at …`：GitHub 端可能已合併。先 `gh pr view` 看 `state=MERGED`，不要重送。
- 較新的 `gh`（2.103 確認過）執行 `gh pr merge --delete-branch` 會一併移除該分支的 worktree。之後 `cd <worktree>; git checkout …` 的 `cd` 失敗，後面的指令會落在主 checkout。用 `cd <worktree> && …` 或 `git -C`。

## 相依 PR 因底層分支被刪而關閉

- 用 `git push origin --delete` 刪底層分支不會自動換 base。先把相依 PR 的 base 改到 main，確認仍開放且 diff 正確，再刪。
- 已關閉的 PR 改 base 會回 `Cannot change the base branch of a closed pull request`。用原 head SHA 恢復遠端分支，依序 `gh pr reopen`、`gh pr edit --base main`，確認 OPEN 後再刪暫時恢復的分支，並重新核對 CI。

含 submodule 的 worktree 見 [worktree 清理](worktree-submodule-cleanup.md)。
