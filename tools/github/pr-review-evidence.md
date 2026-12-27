---
title: GitHub PR review 的證據邊界：commit_id 會重新定位、clean 沒有 review 物件、審查沒有輸出
scope: tools/github
status: active
updated: 2026-12-28
tags: [github, pull-request, code-review, bot, check-run, head-sha]
---

# GitHub PR review 的證據邊界

## 審查 bot 的 SUCCESS 不一定代表審過

- 摘要說有 finding，卻沒有 inline comment 時，內容不可見就無法驗證，改請另一個 provider。
- `Completed`、`COMMENTED`、eyes reaction 都不等於 clean，要有明確的無問題結論，而且 reviewed commit 與最新 head 相符。
- 一個 clean 結論只代表那個 provider 沒找到問題。曾有 Gemini 說沒有意見，之後 Codex 對同一個 head 提出兩個成立的 finding。已觸發的較慢 provider 沒回來前不要合併。

## 不要看錯版本

- **`commit_id` 會隨新 head 重新定位**，不能單靠它證明審的是目前的 head；`original_commit_id` 與 `pull_request_review_id` 仍指向原始審查。
- 由 PR 留言觸發的 workflow，run 的 `headSha` 是預設分支，不是 PR head。
- 有些 bot 在 0 findings 時不建立 review 物件。用 `gh api repos/<owner>/<repo>/commits/<sha>/check-runs` 查該 head。
- `gh pr merge --match-head-commit` 報 `Could not coerce value … to GitObjectID`：要給完整 40 字元 SHA。
- 意見都在無關檔案時，見 [PR 的 base SHA 是舊的](pr-base-sha-stale-workflow.md)。

## 審查逾時或沒有輸出

- 分清是 worker 的硬時限、模型沒有輸出，還是新 push 造成的 superseded，三者都可能顯示 cancelled。沒有新診斷就不要對同一個 head 反覆重跑。
- Gemini Code Assist 在某個 repo 一直沒有輸出：查 Google Cloud 的 Developer Connect 是否缺少該 repo 的連結，連結後執行 `/gemini review`。
- Draft PR 的審查 job 可能直接 `skipping`，先轉成 ready。

## bot 說「這樣編譯不過」

兩個 bot 都說 Unity 的 `FindObjectsByType<T>()` 不帶排序參數會編譯失敗，在 6000.6.7f1 可以編譯。以實測為準，附證據回覆。

重跑 check 的權限問題見 [重跑上游 PR 的 check](rerun-upstream-pr-checks.md)；每輪都有新問題見 [審查沒完沒了](long-review-loops.md)；背景等待見 [監看 PR](background-pr-watcher-pitfalls.md)。

私人細節：私人庫 `profile/pr-review-preferences.md`
