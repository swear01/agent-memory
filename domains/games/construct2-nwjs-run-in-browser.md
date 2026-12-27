---
title: Construct 2／NW.js 遊戲放到瀏覽器：重新整理歸零、倍速失效，以及文字 CLI 盲玩卡住
scope: domains/games
status: active
updated: 2026-12-28
tags: [construct2, nwjs, playwright, headless, automation, save-state]
---

- 專案資料在 `data.js`（JSON），開頭有 UTF-8 BOM。Python 用 `utf-8-sig` 讀，否則報 `Unexpected UTF-8 BOM`。事件表與 CSV 可以拿來查規則。

## 進度與速度

- 重新整理就歸零。要自己把 runtime 的狀態快照存進 IndexedDB，載入後還原。
- runtime 由 `cr_getC2Runtime()` 取得。它比自己的腳本晚建立，載入時設定的倍速會失效，要等它存在後再套用一次；啟動初期 `running_layout` 還是 undefined。

## 讓 agent 用文字 CLI 操作或盲玩

- 有看不見的點擊區，探測程式要把透明物件也列出來。圖片做的按鈕只能顯示 sprite 檔名。
- 瀏覽器窗格被隱藏時遊戲會暫停，看起來像卡住。驗證改用無頭瀏覽器。
- **加速會吃掉提示。** 8 倍速時浮動提示在指令返回前就淡出。CLI 自行記錄出現過的提示文字，或改 1 倍速再點一次。
- **長清單捲動後回不了主畫面。** 返回鍵跑到畫面外，後面串接的指令全部失敗。讀完自動捲回頂部；批次執行時逐一確認每個指令真的有跑。

私人細節：用 `qmd.sh --private` 搜尋「Construct 2 本機版」。
