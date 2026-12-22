---
title: 讀取與修改 Grok Bot 的 Routines：Windows 可背景讀，Mac 的 HAPI session 缺輔助使用權限
scope: tools/grok-bot
status: active
updated: 2026-12-23
tags: [grok-bot, routines, 排程, computer-use, hapi, swairM5, accessibility]
---

# 操作 Grok Bot 的 Routines

- 位置：點 Bot，右欄 Activity → Routines → 排程名稱，會開出含 Instructions 的視窗。同一個視窗裡有 Delete、Edit 和 Active 開關，只讀時不要碰。
- 職缺掃描由「面試」Bot 負責，拆成週一（主要目標公司）和週四（其他公司）兩個排程，所以每家一週只查一次。改其中一個時要一起看另一個。
- Windows 的 Claude 桌面 app 用 computer-use 可以在背景截圖、切換 Bot 和開啟排程視窗。Instructions 的 `Show more` 在背景點不了，會回 `cannot be clicked while Grok Bot is in the background`，需要全螢幕控制。視窗縮到最小時截圖可能失敗，還原後再試。
- swairM5 上由 HAPI 開的 Claude session 能截圖但不能點擊，因為 HAPI 沒有 macOS「輔助使用」權限。開啟後，該機所有 HAPI session 都能控制滑鼠鍵盤，要由使用者自己決定並親手開。
- 開 session 時機器名稱大小寫要完全一致：`--machine swairM5`。寫成 `SwairM5` 會回 `no hub machine matched`。
- 要 Bot 穩定執行，就把抓取寫成程式並逐項留紀錄，Bot 只負責判斷。失敗與未執行要分開回報。
