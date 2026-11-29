---
title: "Finder 最近項目很慢：先查雲端硬碟檔案數"
scope: "tools/macos"
status: active
updated: 2026-11-30
---

Finder「最近項目」開很慢時，先在 `$HOME` 跑 `mdfind 'kMDItemLastUsedDate >= $time.today(-30)'`。查詢本身通常不到 1 秒；要看的是結果裡有多少路徑在 `~/Library/CloudStorage/`。Finder 會向 File Provider（Google Drive 等）逐一要圖示、預覽和同步狀態，雲端檔一多就卡。2026-11 在 SwairM5 上，1,108 筆裡有 1,000 筆是 Google Drive，多半是同步或腳本一次掃過，不是使用者真的開過。

修法：系統設定 → Spotlight → 搜尋隱私權 → `+`，加入「我的雲端硬碟」。代價是 Spotlight 搜不到 Drive。比較輕的替代方案是把最近項目改成列表顯示（⌘2）。驗證：重跑上面的 `mdfind`，CloudStorage 筆數應為 0（當次 1,000 → 0，總數 1,108 → 108）。

Computer use 注意：搜尋隱私權的檔案選擇器由 `com.apple.Spotlight-Settings.extension` 持有鍵盤焦點，`request_access` 找不到這個 bundle，所以 ⌘⇧G 和打字都送不進去。改用滑鼠點選擇器側欄的資料夾，再按「選擇」。
