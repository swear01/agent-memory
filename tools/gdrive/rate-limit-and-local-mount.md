---
title: gdrive 403 defaultPerMinutePerProject：不要用遞迴 tree
scope: tools/gdrive
status: verified
updated: 2026-12-28
tags:
  - gdrive
  - rate-limit
  - google-drive
---

`gdrive` CLI 回報 `403 RATE_LIMIT_EXCEEDED`、`quota_limit: defaultPerMinutePerProject`：共用 OAuth 專案的每分鐘上限暫時滿載。

不要對未知深度或含有大量靜態檔、隱藏工具目錄的資料夾執行遞迴 `gdrive readonly tree`。改用單層 `gdrive readonly ls <FOLDER_ID> --max 50` 逐層查詢。
