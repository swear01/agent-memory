---
title: GitHub PR review 的證據邊界：commit_id 會重新定位、clean 沒有 review 物件、審查沒有輸出
scope: tools/github
status: active
updated: 2026-12-31
tags: [github, pull-request, code-review, bot, check-run, head-sha]
---

# GitHub PR review 的證據邊界

## 盤點 PR 時分開看三件事

用 `gh pr view <n> --json headRefOid,reviews,statusCheckRollup,mergeable,labels`。Bot 結論要對到最新 `headRefOid`（GitHub review 的 `commit.oid`），舊標籤可能還沒更新。CI 另列失敗、取消、進行中與尚無檢查，不要把「沒有失敗」當成全過。合併衝突另看 `mergeable`：`UNKNOWN` 是待確認，`MERGEABLE` 只表示無衝突，不代表已滿足合併規則。剛推送時先比對遠端 SHA，資料尚未更新就不沿用上一版的結論。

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
- Draft PR 的審查 job 可能直接 `skipping`，先轉成 ready。

## Gemini Code Assist on GitHub 沒有 review

[2026-07-17 停用公告](https://developers.google.com/gemini-code-assist/docs/deprecations/consumer-code-review)只涵蓋 Consumer 版。GitHub 個人帳號也能透過 [Google Cloud Developer Connect](https://docs.cloud.google.com/gemini/docs/code-review/set-up-code-assist-github) 使用 Enterprise 版，不能靠帳號類型或 bot 名稱判定停服。

1. 先看 PR 一般留言，不只看 reviews。若 bot 回覆 `You have reached your daily quota limit.`，代表額度耗盡，不是審查通過。依[官方配額](https://docs.cloud.google.com/gemini/docs/quotas)，同一 installation 的 repo 共用每日額度。不要重複觸發，改用其他 reviewer 或等額度恢復。
2. 若完全沒留言，不能斷定是 quota。用下列唯讀指令確認連線為 `GEMINI_CODE_ASSIST`、`COMPLETE`、未停用，且目標 repo 在清單中。若缺連結，經授權補上後再用 `/gemini review` 驗證。

```sh
gcloud developer-connect connections list --project="$PROJECT" --location=us-east1
gcloud developer-connect connections git-repository-links list --project="$PROJECT" --location=us-east1 --connection="$CONNECTION" --format='value(cloneUri)'
```

## bot 說「這樣編譯不過」

兩個 bot 都說 Unity 的 `FindObjectsByType<T>()` 不帶排序參數會編譯失敗，在 6000.6.7f1 可以編譯。以實測為準，附證據回覆。

重跑 check 的權限問題見 [重跑上游 PR 的 check](rerun-upstream-pr-checks.md)；每輪都有新問題見 [審查沒完沒了](long-review-loops.md)；背景等待見 [監看 PR](background-pr-watcher-pitfalls.md)。

私人細節：私人庫 `profile/pr-review-preferences.md`
