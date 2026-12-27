---
title: Codex app-server 的額度欄位名稱，以及額度明明還有卻顯示用完
scope: tools/codex
status: active
updated: 2026-12-28
tags: [codex, app-server, rate-limit, usage, schema]
---

**症狀**：第三方介面顯示 Codex 額度用完（紅色 100%、blocked），官方頁面卻顯示還剩 100%。

**原因**：解析程式找的是 `window_minutes`、`reset_at`，實際送來的是 `usedPercent`、`windowDurationMins`、`resetsAt`（unix 秒），對不上的 5 小時與每週額度被靜默丟掉。訂閱帳號的 credits 餘額本來就是 0，「沒有額度資料＋credits 為 0」就被判成用完。

真實格式用 `codex app-server generate-json-schema` 查（以 0.145.0 確認）；不要相信專案自己的測試，fixture 用的是自創欄位名。沒解析到任何額度時應顯示「未知」。

從 session 記錄讀額度見 [額度用完時停工的 hook](quota-guard.md)。
