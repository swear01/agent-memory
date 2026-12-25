---
title: gdrive 403 defaultPerMinutePerProject 限流避開與本機同步替代
scope: tools/gdrive
status: verified
updated: 2026-12-26
tags:
  - gdrive
  - rate-limit
  - google-drive
---

`gdrive` CLI 在上傳或查詢時若回報 `403 RATE_LIMIT_EXCEEDED`，且細節包含 `quota_limit: defaultPerMinutePerProject`（`quota_unit: 1/min/{project}`），代表共用 OAuth 專案的每分鐘 API 請求上限暫時滿載，不是個人帳號空間或權限問題。

- **避免觸發**：不要對未知深度或含有大量靜態檔、隱藏工具目錄的資料夾執行遞迴 `gdrive readonly tree`。改用單層 `gdrive readonly ls <FOLDER_ID> --max 50` 逐層查詢。
- **替代寫入路徑**：若本機已掛載 Google Drive for Desktop（macOS `~/Library/CloudStorage/GoogleDrive-*/`），可直接以本地檔案複製寫入對應同步資料夾，完全避開 CLI 的共用每分鐘配額。
- **恢復驗證**：限流屬暫時性，等待視窗重置後以單次 `gdrive readonly info <FOLDER_ID>` 確認 API 已恢復，再決定是否重試 CLI 操作。
