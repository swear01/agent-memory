---
title: 拆成多支 PR 後，整合版全綠，但有些行為只留在整合分支
scope: tools/git
status: active
updated: 2026-12-28
tags: [pull-request, split, merge-order, conflict, integration-branch, patch-id]
---

# 拆 PR 後要逐支驗、逐對合

18 支小 PR 合進整合分支，測試通過。拆開驗才發現有幾支各自少一段行為，因為那段只在另一支或整合分支裡：後端已拒絕操作，單獨使用時中間層仍回報成功；某個安全確認只留在 fork，上游 PR 會跳過它。

1. 每支都從上游 `main` 單獨 checkout 後，要重播它聲稱修好的失敗案例，不只跑既有測試。缺的行為補回**那一支**，再拉進整合分支。
2. 兩支都需要的修正就兩邊都放，用 `git patch-id` 確認內容相同。
3. 用腳本兩兩試合併，正反順序都做，也試「先 squash 第一支再合第二支」，比對最後的 Git tree 是否相同。
4. 只是改到相鄰行的衝突，在原 PR 裡調整就能解開。兩支真的要決定同一件事的，不要硬拆，留一個測過的合併提交並寫進 PR 說明。
5. 最後比對 fork 與各 PR 的差異，找出只留在整合版的行為。

合起來測之前，先用 `git log -1` 確認有 merge commit。`git merge origin/<branch>` 可能因 branch 還沒 fetch 而失敗，測試就跑在純 main 上，照樣全綠；改用 `git fetch origin pull/N/head:prN && git merge prN`。

多個獨立 PR 都需要同一個小 helper 時，各放一份最小且簽名一致的版本，並在說明註明。後合併的 PR 只會有很小的衝突，也不必互相疊。

私人細節：私人庫 `profile/agent-working-preferences.md`
