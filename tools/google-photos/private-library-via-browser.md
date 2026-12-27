---
title: Google Photos 私人圖庫：rclone 按日期回空結果，改用瀏覽器捲動收集時會漏照片
scope: tools/google-photos
status: active
updated: 2026-12-28
tags: [google-photos, rclone, cdp, scraping]
---

# 用已登入的瀏覽器按日期列出照片

`rclone` 的 `media/by-day/<日期>` 回空結果，是因為 2025-03-31 起 Library API 只給該工具自己上傳的項目；換另一個走 Library API 的工具也一樣。要一段日期的全部照片，取得同意後經 CDP 接使用者已登入的瀏覽器，見 [Brave CDP](../brave/cdp-remote-control.md)。

**捲動時間軸：**

- 直接大幅捲動會跳過項目，也會衝過頭。從頂部開始，先逐張 `scrollIntoView`，再送滑鼠滾輪事件，邊捲邊依日期收集。
- 腳本要有日期停止條件，讀到比起始日更早的日期就停。

**驗收：** 第一輪回報「全部掃描完成」共 846 項，下載時變成 864 項，差的都在張數最多的那天。再掃一次，逐日比對張數一致才算完成。
