---
title: Git worktree 清理：含 submodule 移除不掉、bad object worktrees/…/HEAD、稽核與 sparse
scope: tools/git
tags: [git, worktree, submodule, cleanup, sparse-checkout]
status: active
updated: 2026-12-28
---

# 含 submodule 的 worktree 無法普通移除

```text
fatal: working trees containing submodules cannot be moved or removed
```

即使已 `git submodule deinit -f -- <submodule>` 並清空目錄，某些 Git 版本仍會因 `<common-git-dir>/worktrees/<name>/modules` 的快取而拒絕。

## 不用 force 的流程（已驗證）

1. 確認 superproject 與每個 submodule 都是 clean，並確認這個 worktree 是自己的。
2. 在該 worktree 執行 `git submodule deinit -f -- <submodule>`。
3. 把 worktree metadata 下的 `modules` 搬到唯一命名的暫存目錄。
4. 執行普通 `git worktree remove <worktree>`。失敗就立刻搬回。
5. 都移除後，把暫存的 `modules` 移進垃圾桶。需要時可從 remote 重新初始化。

確認 commit 已在遠端合併、沒有未保存內容、submodule 沒有未推送工作、沒有程序使用後，也可以直接 `git worktree remove --force`。`--force` 只用來越過 submodule 限制，不是丟棄別人工作的許可。

# 別人的壞 worktree 讓自己的 pull 失敗

`git pull` 回 `fatal: bad object worktrees/<other>/HEAD`：所有 worktree 共用 metadata，那一筆的 HEAD 全是零、鎖定原因為 `initializing`，表示 `git worktree add` 還沒完成或中途被終止。`git worktree prune` 不會清掉鎖定的紀錄。先用 `git worktree list --porcelain` 找出是哪一個、是否還在建立；確定已被放棄後才 `git worktree unlock` 再 `prune`（這一步未驗證）。

# 稽核

- 頂層沒有 `.git` 不代表不是工作根目錄，要查巢狀 repo。把 `git worktree list --porcelain` 和磁碟目錄交叉比對，用 `git rev-parse --path-format=absolute --git-common-dir` 分組。
- 已合併卻顯示未推送：比對本機 HEAD 與已合併來源的 `^{tree}`。相同只代表追蹤的檔案相同，未追蹤與被忽略的檔案要另查。
- `fatal: not a git repository` 可能是 `.git` 的 `gitdir:` 指向已搬走的主 repo，先盤點未保存內容再處理。
- 一次清理幾十個時見 [批次清理](bulk-worktree-cleanup.md)；已合併的分支刪不掉見 [清理已合併的分支](merged-branch-cleanup.md)。

# 新建 sparse worktree 顯示整棵樹被刪

`git worktree add --no-checkout` 後直接 `git sparse-checkout set --cone ...`，index 是空的，`git status` 會列出整棵樹的 staged deletions。只在確定是自己剛建立、還沒人改過的 worktree，執行 `git read-tree -mu HEAD`，再確認 porcelain 為空。來源不明的 dirty worktree 不要這樣修。
