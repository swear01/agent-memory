---
title: Mac 上沒有現成的單機遊戲倍速工具
scope: tools/games
status: active
updated: 2026-12-28
tags: [macos, speedhack, openspeedy, cheat-engine, crossover]
---

2026-09-01 的查詢結果，沒有實機測試；再用前先看這些專案有沒有新進展。

- **OpenSpeedy 只有 Windows 版。** 介面用 Tauri，看起來像跨平台，但核心是 hook `kernel32.dll`、`winmm.dll` 的時間函數。
- **`OpenSpeedyForMac` 是空殼**，倉庫只有一個 README，搜尋結果卻會把它當成 Mac 移植版。
- **Cheat Engine 的 speed hack 在 Apple Silicon 不能用**：`module injection is not yet supported on m1`（issue #2659）。
- Bit-Slicer（issue #46）和 MacCE 只能掃描和改數值。
- 中文搜「Mac 遊戲加速」幾乎都是降 ping 的網路加速器。
- 可行方向：遊戲內建倍速或 mod，或在 Windows 上跑。在 CrossOver 的同一個 bottle 裡跑 OpenSpeedy 只是推論（未驗證）。
