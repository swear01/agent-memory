---
title: ControlCenter brightness HUD repeats after an unmatched brightness-up event
scope: tools/macos
tags: [macOS, ControlCenter, MenuBarAgent, brightness, HUD, keyboard]
status: active
updated: 2026-12-28
---

螢幕喚醒後，亮度 HUD 即使到 100% 仍反覆刷新。視窗擁有者是 `MenuBarAgent`（用 `CGWindowListCopyWindowInfo` 確認），但要重啟的是 ControlCenter。

已記錄的症狀是單次 `displayBrightnessUp (builtin, down)`，無對應 up，約 0.5 秒後進入約 12 Hz 重複。這支持 ControlCenter 維持長按狀態。確切的 key-up 遺失位置、硬體故障、BetterDisplay／Karabiner／虛擬顯示器因果均未驗證。

`killall -TERM ControlCenter` 後 HUD 消失、螢幕保持上線（單次驗證）。保留正常亮度控制及虛擬顯示器服務。
