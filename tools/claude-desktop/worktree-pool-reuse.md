---
title: Claude 桌面版會把已歸檔 session 的 worktree 重新分給新 session
scope: tools/claude-desktop
tool: Claude desktop app
status: active
confidence: high
created: 2026-10-31
updated: 2026-12-28
tags:
  - claude-desktop
  - worktree
  - sessions
---

# worktree 目錄名稱不代表現在是誰在用

- session 歸檔後，`<project-root>/.claude/worktrees/<name>-<hash>` 會「停放」在池子裡；之後開新的 session（例如 `start_session` 的 side session）時，app 可能直接拿這個舊目錄來用，並切到新 branch，目錄名稱不會改。所以 `feature-a-*` 裡的未提交改動，可能是另一個 session 正在做的 feature-b。
- log 長這樣：
  - `[WorktreePool] Reused worktree feature-a-4dd1b5 for session local_<id> (was leased by none, untouched since parked)`
  - `[rebindWorktree] Rebound <project-root>/.claude/worktrees/feature-a-4dd1b5 ... on branch cld/feature-b-218cee`
- 查擁有者：用 `mcp__ccd_session_mgmt__list_sessions` 找出 `cwd` 等於該 worktree 的 session（`get_session` 的 `worktreePath` 也可以），再看目前的 branch。有現任 session 就不要 stash、checkout、clean 或 remove，即使那個 session 沒在跑。曾因直接 `git stash -u` 動到另一個 session 的進行中工作。
- 沒有現任 session 的 dirty worktree，若改動只是重新產生的檔案（例如 bake 出來的縮圖），而 main 之後已重新產生，就不需要保留。
- PNG 是否「只是重新編碼」不能用 `sips` 轉 BMP 後 `cmp` 判斷（色彩格式不同也會不一樣）；用 `uv run --no-project --with pillow==11.0.0` 轉 RGBA 逐像素比。
- squash 合併後 `origin/main..branch` 仍會列出 commit；本機 branch 等於該 PR 的 `headRefOid` 且 PR 已 MERGED，就可以刪。
