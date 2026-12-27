---
title: 向 tiann/hapi 送 PR：bot 審查不出現、當掉、重審與減少輪數
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, github, pull-request, code-review, ci]
---

# 向 tiann/hapi 送 PR

CI 紅燈的判讀見 [已知的偶發與既有失敗](upstream-ci-known-failures.md)。

## bot 審查何時跑

審查由 `github-actions[bot]` 在該 head 的 `Test` 跑完後自動開始，可能要等數小時，**每個 head 只審一次**（2026-12-13 查 workflow）。留言指令（`/gemini review` 等）在上游沒有 workflow 接；留言後出現的審查是自動那一次。

等不到時依序查：

1. `gh pr view <n> -R tiann/hapi --json mergeable,labels`。PR 和 main 衝突時，CI 和 bot 都不跑；merge `upstream/main` 即可。
2. 有沒有 `codex-review:error` 標籤。審查失敗後會貼上，之後的排程一律跳過，換新 head 也不會清掉。規則在上游 `.github/scripts/pr-review.cjs` 的 `skipReason`。
3. `Codex PR Review` 的 run 是否都是 `startup_failure`，見 [Actions 不啟動](../github/actions-not-starting.md)。

外部貢獻者不能移除標籤、手動觸發 workflow 或重跑（`gh run rerun` 回 `Must have admin rights to Repository`）。在 PR 留言請維護者移除標籤，或請他用 `pr_number` 跑 `Codex PR Review`。

## 審查自己當掉，沒有結論

- log 是 `Reconnecting... 10/10`、沒有 findings：模型服務忙碌。編輯 PR 說明會觸發 `edited` 事件，2026-11-27 在多個 PR 上讓同一個 head 重跑成功；已貼 error 標籤時是否仍有效未驗證。服務整天都忙時再觸發也一樣失敗。
- log 是 `Finding is not on a changed line: <檔案>:<行>`：bot 想把意見留在沒改到的行，發布腳本中斷。rebase 到最新 main 產生新 head 可再審一次；第二次仍當掉就請維護者手動審。
- 等待期間可在本機另開 session，對精確的 head 做唯讀審查；能抓到真的問題，但不能寫成上游 bot 已通過。

## 讀結論

- `pr-review` 是綠的只代表審查跑完。結論讀內文（`All stages passed` 或 `Needs changes`），並比對 review 的 `commit_id` 和目前的 head。
- `gh api repos/tiann/hapi/pulls/<n>/reviews` 預設只回 30 筆，輪數多時會讀到舊結論。用 `--paginate | jq -s add`，取最後一筆有 body 的 review。
- 自己 fork 上的審查通過，不代表上游 bot 會通過。

## 已有結論後要重審

只能推新 head。只改 PR 內文或留言說明，結論和 `codex-review:changes` 標籤都不會變。只差說明時，把理由寫成程式註解一起推，曾因此取得通過。

## 減少審查輪數

- 決定不改的意見和理由寫進 **PR 說明**，只回在留言裡時 bot 每輪都會再提。回覆前先核對反駁是否成立。
- 同一類意見第二次出現就停止逐點補，改成一條通用規則，或問資料是不是該由另一層判斷。實例：Pi 的 `ready` 在 launcher 端修了 6 輪、長到 +377 行仍不過；改由 hub 看 `thinking` 後，推播那半只剩 52 行。

核准後沒自動合併：看 `Auto Merge` workflow。2026-12-25 查到它報 `Bad credentials`，只能由維護者換 token 或手動合併。

私人細節：用 `qmd.sh --private` 搜尋「HAPI PR 的審查」。
