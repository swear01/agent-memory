---
title: "從 GitHub 歷史清除私人資料：refs/pull 清不掉、改寫的副作用、公開前怎麼查"
scope: tools/git
status: active
updated: 2027-01-01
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

## 把私有專案公開：另開新 repo，推送前怎麼查

舊 repo 保持私有，乾淨歷史推到新 repo；舊的分支、標籤、Release 附件都不要搬。只用副檔名過濾會漏，實際漏過這些：

- **自己整理、內容卻抄自機密檔的表格**（`.txt`、`.md`、`.tsv`）。拿機密檔的真實數值去比對，不只比檔名。
- 腳本與程式裡寫死的機密常數、`.json` 這類看似無害但其實是 gzip 的編譯產物、base64 或壓縮後內嵌的資料。
- commit 訊息、附註標籤、PDF 與圖片裡的文字、主機名與安裝路徑。
- 掃 `git cat-file --batch-all-objects` 的全部物件，不只掃 main。掃描器先用已知有問題的舊版驗過抓得到。
- 清的人和查的人分開：另找沒看過清理規則的人從頭查，改完再查，直到 0 筆。公開後再從網路 mirror clone 掃一次。

## 私有 repo 的 GitHub Pages 可能是公開的

- 把含 `gh-pages` 分支的歷史推到新 repo，Pages 可能自動開啟；repo 設為私有也擋不住網頁。推完查 `gh api repos/<owner>/<repo>/pages`。
- 關掉 Pages 後 API 已回 404，網址仍可能因 CDN 快取（`max-age=600`）回 200 數分鐘；看回應的 `age`、`x-cache`，過期後再測。
- 搬移網頁時，先讓新網址上線並改好 QR code 與連結，再關舊的。封存 repo 前先處理 Pages 與 wiki，封存後是唯讀。
