---
title: "從 GitHub 歷史清除私人資料：refs/pull 清不掉與改寫的副作用"
scope: tools/git
status: active
updated: 2026-12-29
---

# 從 GitHub 歷史清除私人資料：refs/pull 清不掉與改寫的副作用

- **`refs/pull/*` 清不掉**（推送回 `deny updating a hidden ref`，API 回 `refs/pull/* is read-only`）：除了請 GitHub Support 清除，也可把舊 repo 設為私有、用新 repo 重建，不必刪掉舊的。
- **搜尋索引與向量庫**：更新來源後重建或清理，再查一次是否仍有匹配。
- 個人帳號的 private repo 開不了 secret scanning（`Secret scanning is not available for this repository`，2026-06），可在 CI 跑 Gitleaks。
- **沒碰到的舊 commit 也會換編號**：GitHub 的合併 commit 帶簽章，`git filter-branch` 重寫時會丟掉簽章，之後全部跟著變。用 `--commit-filter` 讓內容與 parent 都沒變的 commit 照原樣保留：
  ```bash
  if [ "$*" = "$(git log -1 --format='%T %P' $GIT_COMMIT | awk '{printf "%s",$1; for(i=2;i<=NF;i++) printf " -p %s",$i}')" ]
  then cat >/dev/null; echo $GIT_COMMIT; else git commit-tree "$@"; fi
  ```
- `git-filter-repo` 報 `ModuleNotFoundError: No module named 'git_filter_repo'` 時，改用內建的 `git filter-branch --index-filter 'git rm -q --cached --ignore-unmatch <檔案>'`。
- **順序**：先請其他人停止推送；`git bundle create <檔> --all` 備份；在全新的 mirror clone 改寫；確認每個分支頂端的檔案樹不變、`git log --all -- <檔案>` 沒有結果；再用 `git push --atomic --force-with-lease=<分支>:<舊 SHA>` 推送，已合併的分支同時刪掉。
- 改寫後，其他 clone 和 worktree 都要對齊新的遠端；從舊歷史推任何分支，都會把檔案帶回來。
- 固定原文連結（permalink）會失效。保存舊 SHA → 新 SHA 對照，更新後用 `git cat-file -e <sha>:<path>` 逐一驗證。
- 刪舊分支前先用 `git worktree list` 排除仍被使用的分支。`git update-ref -d` 不會擋下，該 worktree 會變成 `No commits yet`。
