---
title: macOS computer use：Invalid app、cannotClickOffscreenElement（-10005）、遊戲不吃滑鼠與觸控板設定讀回
scope: tools/computer-use
status: active
updated: 2026-12-28
tags: [computer-use, macos, gui, verification, bundle-id]
---

- **找不到 app。** 中文化的顯示名稱會失敗，改用 bundle ID。有一款遊戲回 `Invalid app`，改用啟動器的 ID 又逾時。列得出 app 不代表看得到畫面，要有目標視窗的截圖才算。
- **`Apple event error -10005: cannotClickOffscreenElement`。** 元素編號已過期，重新取得狀態再選。
- **遊戲忽略合成的滑鼠點擊。** LWJGL 遊戲曾忽略 mouse-down／up，native pipe 回報 sender unauthenticated。鍵盤、截圖或 GameTest 成功不能代替滑鼠操作的驗證，沒做到的要明說。
- `defaults` 沒有某個 key 只代表沒有覆寫，不代表系統設定畫面上是關的。
- 觸控板設定可能要同時寫入並讀回 `com.apple.AppleMultitouchTrackpad` 和 `com.apple.driver.AppleBluetoothMultitouch.trackpad`。
