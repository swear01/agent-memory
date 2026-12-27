---
title: "Agent 開的 worktree 散落各處，清掉後又出現"
scope: tools/git
status: active
updated: 2026-12-28
---

# Agent 開的 worktree 散落各處，清掉後又出現

- 查路徑是誰決定的：看各 worktree 的第一筆 reflog，以及當時交給子 agent 的 prompt。
- 全域規則寫了集中位置，卻仍出現在 `/tmp`：舊路徑除了在已安裝的 skill，也可能寫在 repo 的測試與範例裡，要一起改。
- 交辦時寫明完整路徑，例如 `~/.agent-worktrees/<repo>-<path-hash>/issue-<number>`。
