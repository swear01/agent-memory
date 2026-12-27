---
title: 外部貢獻者重跑上游 PR 的 check：cannot be rerun 與權限
scope: tools/github
status: active
updated: 2026-12-28
tags: [github, gh, actions, rerun, permissions, fork]
---

# 外部貢獻者重跑上游 PR 的 check

- `gh run rerun <id>` 回 `run <id> cannot be rerun; its workflow file may be broken`，不代表 workflow 壞了，也不能直接斷言是權限不足。改用 `gh api -i --method POST repos/<owner>/<repo>/actions/runs/<id>/rerun-failed-jobs` 看狀態碼；403 才是權限問題。
- 不改程式也能重新觸發：關閉 PR 後立刻 reopen，前提是 workflow 有監聽 `reopened`。review bot 因服務端 503 失敗後，這樣做就重新審查並通過。沒有觸發再推空 commit 或 amend；head 會變，要等新 head 的結果。
- 同一帳號在不同 session 用的 token 可能不同：能 push fork branch，不代表能 CreatePullRequest，也不代表有上游的 Actions 權限。
