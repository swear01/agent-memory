---
title: "macOS 桌面已純黑，待機與鎖定畫面仍是空拍：要改 AllSpacesAndDisplays 的 Idle"
scope: tools/macos
status: active
updated: 2026-12-28
tags:
  - macos
  - wallpaper
  - screensaver
  - lockscreen
---

- 設定檔是 `~/Library/Application Support/com.apple.wallpaper/Store/Index.plist`（binary plist，用 Python 的 `plistlib` 讀寫）。真正生效的是頂層的 `AllSpacesAndDisplays`，裡面 `Type: idle`、`Idle.Content.Choices[0].Provider` 是 `default`，`default` 代表內建空拍。只改 SystemDefault、Spaces、Displays 底下的 Idle 都沒用。
- 修法：先備份，把 `AllSpacesAndDisplays.Idle.Content` 換成跟 Desktop 一樣的 image choice（`com.apple.wallpaper.choice.image`，指向 `~/Pictures/pure-black.png` 的 file URL），再 `killall WallpaperAgent`。
- 改完列一次所有 Provider，只要還有任何一個 `default`，就代表沒改完。
- 回報前一定要驗證：`open -a ScreenSaverEngine`，等 6 秒後 `screencapture -x`，看截圖是不是全黑，然後 `killall ScreenSaverEngine`。
