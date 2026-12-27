---
title: "Minecraft client mixin：macOS 按 F11 改桌面解析度，以及主選單前就退出"
scope: domains/minecraft-modding
status: active
updated: 2026-12-28
tags: [minecraft, macos, glfw, fullscreen, mixin, retina]
---

環境：Minecraft 1.21.1、NeoForge、GLFW 3.3.x、Retina 螢幕。玩家端的處理見 [全螢幕比例怪或關不掉](../../tools/prismlauncher/macos-native-fullscreen.md)。

**原因。** 桌面是 1470×956 的 HiDPI 模式，GLFW 可選的全螢幕模式最小是 1920×1200，所以會切到最接近的那個。把 `options.txt` 的 `fullscreenResolution` 寫成目前的桌面模式沒有用。

**可行。** 用只在 macOS 生效的 mixin，把 F11 改成無邊框視窗，不把視窗交給 GLFW monitor。實測視窗是 (0,0) 1470×956，桌面模式不變。寫這個 mixin 時：

- 建立初始視窗時也會走 `setMode(monitor=0)`。若當成「退出全螢幕」去改 Cocoa 視窗屬性，會在啟動時 `SIGTRAP`（`_crashOnException`，exit 133）。只有真的進入過自製全螢幕的視窗才走退出流程。
- monitor 一直是 0，Minecraft 會以為自己是視窗模式，下一次 F11 就不會退出。只在 `setMode()` 裡回報「目前是全螢幕」。

**自動測試的關閉。** 全螢幕下直接 ⌘Q，`latest.log` 已有 `Stopping!`，Render thread 卻卡在 `Window.updateDisplay → glfwSwapBuffers`，不是模組死鎖。可加 watchdog：看到 `Stopping!` 後卡住幾秒就只終止那個 PID，並記為強制結束。只用在可丟棄的測試世界。

## Client mixin 讓遊戲在主選單前退出

GameTest 是 server，碰不到 client mixin；改完要實際啟動一次 client。Log 停在套用 `Window` 的 mixin。最後一行停在哪個 mixin 不等於原因，把它的介面改成 `public` 沒有用；先等到並讀完整的 `crash-reports/`。

1. **`IllegalClassLoadError`：一般程式碼或另一個 mixin 引用了 mixin package 裡的類別。** 同 package 內另一個 mixin 的內部類別也一樣。共用的介面和 helper 放在 mixin package 之外；能用原版 API（例如 `window.isFullscreen()`）就不要自己加。
2. **`Minecraft.disconnect()` 不只在玩家離開世界時呼叫。** Quick Play 第一次載入世界前，原版也會先呼叫一次做清理，那時還沒有 `level`。hook 先檢查 `level != null`。

離開世界時切回視窗不需要存取 `Window` 的私有成員：`Window.toggleFullScreen()` 翻轉狀態，`disconnect()` 隨後的強制 tick 會執行 `updateDisplay()` 套用。
