---
title: Windows 工作列消失時辨認仍持有桌面元件的舊 Explorer
scope: machines/swear01-pc
status: active
updated: 2026-11-29
---

Windows 11 26H2 上，工作列消失且重啟 Explorer 後一再卡住時，先列出同一登入階段的所有 explorer.exe，記下啟動時間，並用 Shell_TrayWnd 的擁有者辨認目前的工作列程序。曾觀察到舊 Explorer 在登入時啟動，仍持有桌面視窗。新 Explorer 的工作列視窗雖有正常尺寸，執行緒卻在 TrayUI::BootImmersiveShell 等待 UwpWindowManagerBridge 初始化。

本次經使用者確認沒有檔案複製或搬移後，只結束已辨認的舊程序。原本卡住的新 Explorer 隨即恢復回應，StartMenuExperienceHost 也啟動了。驗收時檢查工作列能回應訊息、通知區已建立，並請使用者實際點開「開始」。多個 Explorer 可以正常共存，僅憑程序數量不足以判斷要結束哪個程序。最初讓舊程序殘留的事件尚未確認。
