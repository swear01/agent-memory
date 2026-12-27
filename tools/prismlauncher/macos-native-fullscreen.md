---
title: macOS 上 Minecraft 全螢幕：比例怪、沒有獨立桌面、關閉後黑畫面
scope: tools/prismlauncher
status: active
updated: 2026-12-28
tags: [minecraft, prism-launcher, macos, fullscreen, resolution]
---

遊戲內建的全螢幕（F11）和 macOS 原生全螢幕（綠色按鈕、Control-Command-F）是兩套獨立狀態（Mojang MC-40597），不要混用。

- **F11 後比例不對、桌面解析度變了。** 內建全螢幕會接管螢幕並切換顯示模式，實測切成 1920×1200；改 `fullscreenResolution` 沒有用。
- **想要正確比例和獨立桌面：** `options.txt` 設 `fullscreen:false`，Prism 視窗設一般大小，開啟後按綠色按鈕（1.18.2 實測可用）。Prism 沒有「啟動時自動進入原生全螢幕」的設定。
- **按關閉後只剩黑畫面，程序不結束。** 兩種全螢幕下直接關閉都遇過（1.21.1、NeoForge），不是模組死鎖。先回到有標題列的一般視窗（F11 或綠色按鈕，看當初怎麼進的），再按 ⌘Q。
- **自動測試要一啟動就全螢幕：** 用 F11 那一套，啟動前在 `options.txt` 寫 `fullscreen:true` 並刪掉舊的 `fullscreenResolution`。instance 的視窗寬高只決定退出全螢幕後的大小，Prism CLI 沒有全螢幕參數。

從模組端修正 F11 見 [無邊框全螢幕 mixin](../../domains/minecraft-modding/macos-fullscreen-resolution.md)。
