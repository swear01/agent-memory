---
title: Brave 分頁自動化中斷時，先核對原分頁與送出結果
scope: tools/brave
status: active
updated: 2026-12-31
tags: [brave, macos, accessibility, browser-automation]
---

遇到 `Debugger unattached` 或 `another extension UI is open on this page`，先確認自動化工具能否連回原分頁。這些提示本身無法證明使用者看得到擴充功能彈窗。`noWindowsAvailable` 也不足以判定螢幕已鎖定。

1. 用分頁 ID 和網址核對原分頁。同網址可能有多份表單，切換後先查哪些欄位已有值。
2. 若分頁連線逾時，可用 macOS 輔助使用介面核對前景視窗和網頁內容。若同一 bundle ID 對應多個副本，選實際執行中的完整路徑。不要固定記錄暫時性路徑。
3. 畫面和輔助使用資訊可能不同步。輸入後重新確認欄位與焦點，避免重複貼上。遇到 `elementHasNoFrame`，重新讀取目前頁面再決定下一步。
4. 若操作可能已送出，先查完成提示、確認信或帳戶狀態。使用者已手動送出時，直接接續驗證。信箱驗證成功與已用保存的密碼登入是兩個不同的結果。
