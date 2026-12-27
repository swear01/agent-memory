---
title: Windows 工作列消失：找出仍持有桌面元件的舊 Explorer
scope: tools/windows
status: active
updated: 2026-12-28
tags: [windows, explorer, taskbar]
---

# Windows 工作列消失，重啟 Explorer 也沒用

**症狀（Windows 11 26H2）：** 工作列消失，重啟 Explorer 後一再卡住。

**原因：** 登入時啟動的舊 `explorer.exe` 還活著，仍持有桌面視窗。新 Explorer 的工作列視窗尺寸正常，但執行緒停在 `TrayUI::BootImmersiveShell`，等 `UwpWindowManagerBridge` 初始化。舊程序為何殘留尚未確認。

**做法：**

1. 列出同一登入階段的所有 `explorer.exe` 和啟動時間。
2. 用 `Shell_TrayWnd` 的擁有者找出目前的工作列程序。
3. 先確認沒有正在進行的檔案複製或搬移，再只結束辨認出的舊程序。

多個 Explorer 同時存在可以是正常的，不能只憑數量決定結束哪個。

**檢查：** 工作列能回應訊息、通知區已建立，並請使用者實際點開「開始」。
