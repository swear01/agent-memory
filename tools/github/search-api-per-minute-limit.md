---
title: gh search 連打撞每分鐘上限，或平行下載 Actions log 用完整個帳號的 GitHub API 額度
scope: tools/github
status: verified
updated: 2026-12-28
tags: [gh, github-api, rate-limit, search]
---

曾有一個 agent 平行下載大量 Actions job log，幾分鐘內用完帳號每小時 5,000 次的 core 額度，同帳號正在開 PR 的 session 也被擋。錯誤文字和 Search API 每分鐘上限相同，都是 `HTTP 403: API rate limit exceeded for user ID …`，用 `gh api rate_limit` 分辨。

- Search 上限是每分鐘 30 次（code search 10 次），迴圈跑約 25 次 `gh search` 就撞到。每次間隔 ≥2.5 秒；撞到時照 `retry-after`，沒有就等 60 秒。
- 額度以使用者計算：同帳號在多台機器上的 agent 共用同一份（文件寫 personal rate limit，跨 token 共用屬推論）。GitHub App 只對安裝的 repo 有獨立額度，對別人的 repo 和 Search 上限都沒幫助。
- 批次下載前後看 `core.remaining` 和 `reset`，先抽樣、一次一份，剩不到一半就停。以查到的 `reset` 判斷是否恢復，不要聽 agent 說「已重置」。
- 通知同帳號的其他 session 等重置，免得被當成權限問題處理。
- 公開 repo 的留言和 PR 狀態可以改用不帶登入的請求讀，走以 IP 計的另一份額度。
