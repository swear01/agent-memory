---
title: "SQLite 整理、大量刪除與 dbstat 會卡住線上服務多久，以及大小估算變成 0"
scope: tools/sqlite
status: active
updated: 2026-12-28
tags: [sqlite, vacuum, incremental_vacuum, dbstat, fts]
---

# SQLite 整理、大量刪除與 dbstat 會卡住線上服務多久

- 線上原地整理 1.25 GB 擋住寫入 72 秒；複製成整理好的新檔、檢查、再換上只要 13 秒，期間沒有寫入失敗。先查磁碟空間；換檔那一步要另外做強制中斷測試。
- **長期做法：** `auto_vacuum=INCREMENTAL`（預設 0）加分批 `incremental_vacuum(500)`，每步中位數 18–53 ms。現有的庫要先設定，再跑一次完整 `VACUUM` 才會生效。`FULL` 每次刪除都搬頁面，寫入多時不划算。
- 單執行緒服務一次刪 24 萬列卡住 16 秒，時間主要花在全文索引。刪除、統計、打包都要分小批。
- 8 GB 的庫用 `dbstat` 掃一次要 109 秒，不能放在即時頁面。需要大小就在寫入和刪除時累計。
- **`no such table: dbstat`**：Bun 1.3.14 的 macOS 版有、Linux 版沒有。準備估算的退路並標明是估計值。
- **估算結果是 0**：`LENGTH(a) + LENGTH(b)` 只要一欄是 NULL，整個式子就是 NULL。每欄都包 `COALESCE(LENGTH(x), 0)`。
