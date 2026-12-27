---
title: "Spotlight 與 Google Drive：Finder 最近項目很慢、mdfind 搜不到同步資料夾的檔案"
scope: tools/macos
status: active
updated: 2026-12-28
tags: [macos, finder, spotlight, mdfind, google-drive, drivefs]
---

# Spotlight 與 Google Drive

## Finder「最近項目」很慢

先在 `$HOME` 跑 `mdfind 'kMDItemLastUsedDate >= $time.today(-30)'`。查詢本身通常不到 1 秒；要看的是結果裡有多少路徑在 `~/Library/CloudStorage/`。Finder 會向 File Provider（Google Drive 等）逐一要圖示、預覽和同步狀態，雲端檔一多就卡。

- 修法：系統設定 → Spotlight → 搜尋隱私權 → `+`，加入「我的雲端硬碟」。代價是 Spotlight 搜不到 Drive。比較輕的替代方案是把最近項目改成列表顯示（⌘2）。
- 驗證：重跑上面的 `mdfind`，CloudStorage 筆數應為 0（當次 1,000 → 0，總數 1,108 → 108）。
- Computer use 注意：搜尋隱私權的檔案選擇器由 `com.apple.Spotlight-Settings.extension` 持有鍵盤焦點，`request_access` 找不到這個 bundle，⌘⇧G 和打字都送不進去。改用滑鼠點選擇器側欄的資料夾，再按「選擇」。

## `mdfind` 搜不到 Drive 裡的檔案

- 改用 `find` 查確定的子資料夾，或用 Drive connector 以標題搜尋。檔名可能是範圍寫法（例如 `L13-L18`），只搜單一編號會漏。
- DriveFS 檔案缺 `com.google.drivefs.item-id#S` 表示可能沒上傳，本機讀得到不代表雲端有。`touch`、刪 quarantine 曾無效；以相同內容的新檔取代卡住的本機副本後取得 ID，動手前先查遠端是否已有同名檔。
