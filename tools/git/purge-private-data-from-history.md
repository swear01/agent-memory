---
title: "從 GitHub 歷史清除私人資料：refs/pull 清不掉與改寫的副作用"
scope: tools/git
status: active
updated: 2026-12-28
---

# 從 GitHub 歷史清除私人資料：refs/pull 清不掉與改寫的副作用

- **`refs/pull/*` 清不掉**（推送回 `deny updating a hidden ref`，API 回 `refs/pull/* is read-only`）：除了請 GitHub Support 清除，也可把舊 repo 設為私有、用新 repo 重建，不必刪掉舊的。
- **搜尋索引與向量庫**：更新來源後重建或清理，再查一次是否仍有匹配。
- 個人帳號的 private repo 開不了 secret scanning（`Secret scanning is not available for this repository`，2026-06），可在 CI 跑 Gitleaks。
- 只改 metadata 時，先確認工具會不會重寫早期簽章。`git filter-branch --env-filter` 曾擴大受影響範圍。
- 固定原文連結（permalink）會失效。保存舊 SHA → 新 SHA 對照，更新後用 `git cat-file -e <sha>:<path>` 逐一驗證。
- 刪舊分支前先用 `git worktree list` 排除仍被使用的分支。`git update-ref -d` 不會擋下，該 worktree 會變成 `No commits yet`。
