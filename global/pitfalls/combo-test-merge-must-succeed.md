---
title: 組合測試前，先確認 PR 真的合併進臨時 worktree
scope: global/pitfalls
status: active
updated: 2026-11-30
---

在臨時 worktree 把一個或多個 PR 合併到 main 上做組合測試時，`git merge` 若失敗，後面的測試其實是在純 main 上跑，結果照樣全綠，看起來像通過。另開的 session 建的 branch 可能還沒出現在 `origin/*`，用 `git merge origin/<branch>` 就會靜默失敗（指令串在 `&&` 之後或輸出被吞掉時尤其容易漏看）。

做法：用 `git fetch origin pull/N/head:prN && git merge prN` 取 PR head，並用 `git log -1` 確認出現 merge commit、新檔案確實存在，才採信測試結果。
