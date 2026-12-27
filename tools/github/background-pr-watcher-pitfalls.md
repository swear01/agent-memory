---
title: "背景監看 PR 的 CI 與審查：誤報完成或進行中，與 gh event listen 403"
scope: tools/github
status: active
updated: 2026-12-28
tags: [github, pull-request, ci, watcher, rate-limit, gh]
---

# 背景監看 PR 的常見錯誤

- **以為在跑，其實沒有。** 顯示 `queued` 就回報「持續監看中」，實際執行 0 秒。啟動後要讀回 PID 和第一筆輸出。
- **同名 check 有新舊兩筆。** 每個名稱只取最新一筆。
- **「審查進行中」的留言被當成結果。** 要同時看最終結論和 reviewed commit。
- **別的 session 開新 PR、衝突解除、修改 PR 說明也會觸發。** 固定 PR 編號，只在變成有衝突時通知；先和已回覆過的意見比對，相同就不要重複回覆。

彙總用的 check（例如只跑 2 秒的 `test`）會跟著其他項目變紅，先找出真正失敗的那一項。

## 等待用的指令

`gh` 可能提示改用 `gh event listen`。帳號沒開通時回 HTTP 403 `Event subscriptions are not enabled for this account`，重試沒有用，改用 `timeout <秒> gh pr checks <n> --watch -i 30`。一定要有總時限（曾空等 22 小時以上）；exit 124 只是等待逾時，不是檢查失敗，要重查實際狀態。

判定審查是否有效見 [PR review 證據](pr-review-evidence.md)；一般等待條件見 [等待條件寫錯](../../global/pitfalls/wait-condition-fires-early-or-never.md)；額度見 [額度](search-api-per-minute-limit.md)。
