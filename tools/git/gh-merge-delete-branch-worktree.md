---
title: gh pr merge --delete-branch 不能刪掉仍被 worktree checkout 的本機分支
scope: tools/git
tool: gh
status: active
created: 2026-09-14
updated: 2026-12-06
tags: [git, worktree, gh, merge]
---

# `gh pr merge --delete-branch` 與 agent worktree

在 task worktree 裡執行：

```bash
gh pr merge <n> --merge --match-head-commit <sha> --delete-branch
```

可能先失敗：`'main' is already used by worktree at <main-checkout>`。
改到 main checkout 再執行。GitHub 端仍可能已經合併成功；先 `gh pr view`
確認 `state=MERGED`，不要重送 merge。

遠端分支刪掉之後，本機 `git branch -d <feature>` 仍會失敗，若另一個
worktree 還 checkout 該分支：

```text
cannot delete branch '<feature>' used by worktree at <task-worktree>
```

正確順序：確認 GitHub 已合併 → 確認 task worktree 乾淨 → 普通
`git worktree remove` + `git worktree prune` → 在 main checkout
`git branch -d <feature>`。若普通移除只因 submodule 被拒絕，完成歸屬、
乾淨狀態與無使用中程序檢查後可用 `--force`；見
[子模組清理](worktree-submodule-cleanup.md)。2026-09-28 使用者已要求移除
`personal-pr-workflow` 的強制清理禁令。

2026-09-12 在 `deepseek-latch-gateway` PR #14 與 docs PR #15 各發生一次，
GitHub merge 都已成功，只有本機刪分支失敗。

## 有相依 PR 時先保留已合併分支

若另一個 open PR 以當前 head branch 為 base，底層 PR 合併時先保留其遠端分支。把相依 PR 的 base 改到 main、確認仍開放且 diff 正確，再刪除底層分支。AIG #52 由 gh 2.103.3 用 `gh pr merge --delete-branch` 合併後，相依的 #54 被關閉。對已關閉的 PR 下 `gh pr edit --base main` 會收到 `Cannot change the base branch of a closed pull request`。可用已合併的精確 head SHA 恢復原遠端分支，依序 `gh pr reopen`、`gh pr edit --base main`，確認 PR OPEN 且正確指向 main 後再刪暫時恢復的分支。用 `git push origin --delete` 刪分支時，GitHub 不會自動改相依 PR 的 base，相依 PR 會直接關閉。2026-12-06 AIG 一次腳本合併 #67、#68、#70：#68 回報 `not mergeable` 後，迴圈仍刪了 #68、#70 的分支，#68、#70、#71 都被關閉。每個合併都要單獨確認 `state=MERGED`，失敗就停下；接著先改下一個 PR 的 base，最後才刪舊分支。保留原 PR、head、review 與討論，並重新核對最新 head 的 CI 和合併條件。 [AIG CPU #52](https://github.com/swear01/AIG/pull/52) · [AIG GPU #54](https://github.com/swear01/AIG/pull/54)
