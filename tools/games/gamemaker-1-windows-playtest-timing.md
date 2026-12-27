---
title: Windows 上 GameMaker Studio 1.x 開高 room_speed 卻跑不快
scope: tools/games
status: active
updated: 2026-12-28
tags: [gamemaker, windows, room_speed, playtest, timing]
---

**症狀。** 本機 GameMaker Studio 1.x runner（實例是《Minimalism》）設 `room_speed = 300`、關 VSync、降低繪製頻率後，16 個遊戲步仍要約 0.23–0.26 秒。`fps_real` 顯示超過 2,000，和牆鐘時間量得的更新率不同。

**做法。** 在測試副本的 `options.ini` 加：

```ini
[Windows]
AlternateSyncMethod=1
SleepMargin=15
```

128 步降到約 0.40–0.44 秒，接近原本 60 步／秒的五倍速。兩項設定沒有分別驗證，也沒試過其他版本。實際速度用遊戲步數除以外部量得的秒數。

- 高速時事件回呼後幾步內讀到的狀態可能尚未同步，以外部讀回為準。

失焦推進與掛機巡檢見 [自動操作單機遊戲](automate-from-live-game-state.md)。
