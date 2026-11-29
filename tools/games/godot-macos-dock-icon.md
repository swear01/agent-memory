---
title: Godot 4.7 在 macOS 試玩時，Dock 顯示專案圖示的做法
scope: tools/games
status: active
updated: 2026-11-30
---

用 Godot.app 直接跑專案（`--path`，含啟動器試玩）時，Dock 會顯示 Godot 自己的圖示。在 Godot.app 裡跑，`config/icon` 和 GDScript 的 `DisplayServer.set_icon()` 都改不了這個圖示。這兩條路都走 `NSApp.setApplicationIconImage`，而 Godot.app 本身附帶 Icon Composer 圖示（`CFBundleIconName` + Assets.car）。在 macOS 27.2 上，Dock 依然顯示 Godot 圖示。釋出版 build 的 `main.cpp` 甚至會因為 bundle 已有內建圖示，直接略過專案圖示。

有效做法是在原生擴充裡把圖示直接畫上 Dock tile：`NSApp.dockTile.contentView = imageView`，再呼叫 `[NSApp.dockTile display]`。常見陷阱如下：
- `imageViewWithImage:` 建出的 view 和圖片一樣大，例如 512 點。tile 只有 128 點，畫面上只會看到圖片左上角那塊透明區。要把 frame 設成 `dockTile.size`，並設 `imageScaling = NSImageScaleProportionallyUpOrDown`。
- QuickLook（`qlmanage -t`）產生的 PNG 是不透明白底。NSImage 可以直接載入 SVG，並保留透明與陰影。
- macOS 圖示要自己畫標準外形：1024 畫布，置中 824×824 圓角方形（距邊 100），圓角半徑 185.4，加上陰影。用滿版方圖會沒有圓角。
- 若設了 `application/config/macos_native_icon`，編輯器版 build 會在 `Main::start` 執行 `set_native_icon`，蓋掉先設好的 tile。
- 根因（2026-11-30 經 Dock 日誌確認，使用者已看到圖示）：啟動器先把 activation policy 設成 `Prohibited`、再改回 `Regular`。這段期間 Dock 會為同一個 process 同時保有兩個 tile：一個即將刪除的舊 tile 和一個新 tile。舊 tile 要 0.3–0.8 秒後才會清掉，在那之前送出的所有 tile 圖（包括 Godot 自己的 icon）都畫到舊 tile 上，新 tile 便保持 Godot 圖示。`dispatch_async` 不夠晚。改成在 `Regular` 之後 1、3、10 秒各重畫一次（`dispatch_after`），並先用 `dlopen(self, RTLD_NOLOAD|RTLD_NODELETE)` 固定 dylib，避免延遲 block 執行時程式碼已被卸載。查證方式：`log show --predicate 'subsystem == "com.apple.dock"'`，看 `SetProcessBitmap` 是否出現在 `_emptyDeleteList` 之後。

驗證方式：請使用者看 Dock 確認。agent 沒有權限看到 Dock，自己無法驗證。實作在 swear01/game_per_week 的 `ascend/macos/background_launch.m`（PR #38 / #39 / #44）。
