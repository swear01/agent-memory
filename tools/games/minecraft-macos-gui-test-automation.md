---
title: "macOS 上自動化 Minecraft GUI 測試：Invalid app: java、文字輸入與虛空測試世界"
scope: tools/games
status: active
updated: 2026-12-28
tags: [minecraft, prismlauncher, macos, glfw, computer-use, lwjgl]
---

環境：Prism Launcher、Minecraft 1.21.1、NeoForge、Apple Silicon。啟動見 [自動啟動並進世界](../prismlauncher/automated-launch-into-world.md)，全螢幕見 [兩種全螢幕](../prismlauncher/macos-native-fullscreen.md)。

- **Computer Use 回 `Invalid app: java`。** 遊戲是沒有 bundle id 的 Java 子程序。可用 Prism 的 WrapperCommand，經 `open -n -W X.app --args "$@"` 啟動一個有 Info.plist 的 `.app`，再 exec 原指令；直接執行 app 裡的檔案沒有用。Prism 透過 stdin 傳啟動腳本，`open` 會切斷它，要用 FIFO 轉接。這樣關閉時 Java 曾卡在 `glfwSwapBuffers`，所以由人測試時要清空 wrapper。
- **文字輸入不可靠。** LWJGL 收不到剪貼簿貼上和 Unicode 事件；中文輸入法會打亂指令；輸入 `e` 會把介面關掉。準備工作改放 datapack：預放方塊、`/tp ... facing` 對準、切快捷欄觸發。
- 螢幕鎖定時截圖和送鍵都會失敗，最前面的程序是 `loginwindow`。

## 可重建的虛空測試世界

拿同版本世界的 `level.dat` 當範本，把 overworld 產生器改成 `minecraft:flat`＋`the_void`＋一層空氣，關掉 features 和 structures。除了 `playerdata/`，還要刪 `level.dat` 的 `Data/Player`，否則會沿用舊位置和背包。
