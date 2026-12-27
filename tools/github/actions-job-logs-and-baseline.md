---
title: 用 gh 讀 Actions job log 與 artifact，並和 main 比對失敗的測例
scope: tools/github
status: active
updated: 2026-12-28
tags: [github-actions, gh, logs, artifact, baseline, flaky]
---

# 用 gh 讀 Actions job log

## 讀不到 log 或 artifact

- `gh api repos/<owner>/<repo>/actions/jobs/<job-id>/logs` 回 `the response contains terminal escape sequences`：加 `--allow-escape-sequences`，不是權限問題。批次前先用一個 job 試；曾漏掉參數，300 份全失敗。
- `… is still in progress; logs will be available when it is complete`，或 job 剛結束時回 404：等整個 run 到終態再抓。
- **重跑會刪掉前幾輪的 artifact**，名稱加上第幾輪也留不住。每輪結束先下載再觸發下一輪。
- `gh run rerun` 後可能暫時仍顯示上一輪的 `completed/success`，用 `run_attempt` 確認。
- 批次下載會用完整個帳號的 API 額度，見 [額度](search-api-per-minute-limit.md)。

## 判斷紅燈是不是 main 本來就有的

main 最新的 commit 可能因為 path filter 沒跑這個 workflow。用最近一次有跑的祖先來比對，並確認兩者之間相關檔案沒有差異。
