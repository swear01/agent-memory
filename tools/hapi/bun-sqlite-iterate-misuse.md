---
title: HAPI 用 Bun SQLite 的陷阱：bad parameter or other API misuse、Linux 缺 dbstat 回 500、schema 版本較新仍缺表、刪除數量不對
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, bun, sqlite, dbstat, cascade]
---

# HAPI 用 Bun SQLite 的陷阱

讀 live Hub 的資料庫會讓 Hub 崩潰，見 [hub SQLite lock](hub-sqlite-lock-crash.md)。

## `bad parameter or other API misuse`

Bun 1.3.14 實測：快取的 `db.query(...).iterate()` 找到第一筆就 return，之後重複查詢可能報這個錯。改用獨立的 `db.prepare`，並以 try/finally 呼叫 `statement.finalize`。

## Storage insights 在 Linux 回 500

- 原因：當時 Linux 的 Bun 1.3.14 沒有 `ENABLE_DBSTAT_VTAB`，macOS 的有，所以開發時看不到。
- 修法：缺 dbstat 時用欄位內容長度估算每表大小，保留精確行數，並以 `breakdownApproximate` 標明是估算；它不等於實際磁碟用量。

## 新 binary 拒絕啟動，`user_version` 卻比較新

Fork 有自己的 schema 編號時，會跳過上游較早的 migration：顯示 V27，卻缺 `events`、`event_links`。更新前比對實際 schema 物件；補償 migration 先在備份上驗證，不要手動建表。

## 刪除數量不對

`changes` 包含 cascade。數直接刪除的列改用 `DELETE … RETURNING id`。刪除 session 前同時檢查 DB 與 live SessionCache，任一不符就整筆拒絕。
