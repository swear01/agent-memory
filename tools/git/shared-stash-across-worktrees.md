---
title: "共用 worktree 的 stash 與 baseline 判斷"
scope: "tools/git"
status: active
updated: 2026-12-22
---

# 共用 worktree 的 stash 與 baseline 判斷

## git stash 在同一 repository 的所有 worktree 間共用

- 症狀：平行 session（例如 hapi 的兩個 session） 各自做 `git stash push <file>` → 跑測試 → `git stash pop`，pop 到的可能是對方的 stash。
- 原因：refs/stash 存在共用的 common git dir。實際發生時，一邊的 `codexSessions.ts` 修改跑到 `issue-2045-tool-only-tail`，另一邊的 `message-window-store.ts` 修改跑到本 worktree。
- 規則：多個 session 共用同一 repository 的 worktree 時，不要用 `git stash` 暫存修改，包括驗證「測試在未修正時失敗」。改用 `git diff > /tmp/<task>.patch && git checkout -- <paths>`，跑完再 `git apply /tmp/<task>.patch`；或在 upstream base 另開 detached worktree 跑 baseline。
- 復原：若 pop 後 `git status` 出現不屬於本任務的檔案，先停止。用 `git worktree list` 掃描所有 worktree 的 status，找出交換對象；各自 `git diff` 存成 patch，比對確認後再還原。不要直接 checkout 掉對方的修改。

## 用乾淨上游確認缺陷再提出修正

- 以獨立、乾淨且版本明確的上游工作樹對照重現。工作樹版本表現良好並不證明上游需要修復。
- 上游缺陷與本地未提交修改造成的行為要分開記錄。例如本地捲動卡頓可能混入前一個 session 留下的未提交 guard。
- 保留既有的髒工作樹，不為了取得乾淨基線而丟棄他人修改。
- 不要把助手陳述或修復計畫當成已驗證的結果。
- 適用於共享 checkout 或多個 agent 曾修改的專案。
