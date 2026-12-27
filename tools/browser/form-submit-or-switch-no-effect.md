---
title: 內建 webview 自動化：按了送出沒反應（confirm 被自動取消）
scope: tools/browser
status: active
updated: 2026-12-28
tags: [webview, dialog, confirm, alert]
---

webview 自動化沒有先設定對話框行為時，`confirm` 可能被自動取消，看起來就像按了送出卻沒反應。使用者明確授權這個不可逆的送出後，先把對話框預設設成接受（例如 `setDefaultDialogAction('accept')`），再點送出。重新載入後核對完成訊息與鎖定狀態。
