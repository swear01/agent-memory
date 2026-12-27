---
title: 多個平行 PR 改同一份清單：重解衝突時漏掉剛合併的修改、CONFLICTING 與 merge-tree 誤判
scope: tools/git
status: active
updated: 2026-12-28
tags: [git, rebase, conflict, parallel-agents, coding-agent]
---

## 多個平行 PR 都改同一份清單或紀錄

十多個 agent 各開一個 PR，都在同一支腳本加一種模式、在同一份文件加一節。每合併一個，其餘就可能衝突。

- **從最新的整合分支重建，再加回這個 PR 自己的部分，不要沿用先前解好的檔案。** 曾因此漏掉剛合併進來的模式和 helper，檔案沒有衝突標記。重建後逐一確認整合分支已有的模式都還在。
- GitHub 顯示 `CONFLICTING`，本機卻說沒有衝突：先 `git fetch` 最新 tip。不要只確認舊的 base commit 是 head 的祖先就判定是誤報。
- **用 `git merge-tree` 試合併，以為沒有衝突。** 它的輸出在衝突標記前可能多一個 `+`，只比對行首的 `<<<<<<<` 會漏掉。看退出狀態與完整輸出（未另外驗證）。
