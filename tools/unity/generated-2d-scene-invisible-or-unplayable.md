---
title: agent 產生的 Unity 2D 場景測試全綠，打開卻看不到東西、不能玩，或改了 builder 沒反應
scope: tools/unity
status: active
updated: 2026-12-28
tags: [unity, 2d, sprite, collider, camera, play-mode, verification]
---

一個用程式擺出來的 2D 場景，101 個 Edit／Play Mode 測試全過，打開後只見一片白、障礙物沒作用、玩家到不了接點。那些測試只查元件存在、layer、`localScale` 與程式內的邏輯結果。

| 看到的現象 | 原因 | 該檢查什麼 |
| --- | --- | --- |
| 物件完全看不見 | `SpriteRenderer` 存在，但 prefab 的 `sprite` 是空的 | 每個 renderer 的 `sprite != null`，prefab 也要查 |
| 整個畫面一片白 | 白色方塊圖的 Pixels Per Unit 是 1，物件放大 100 倍蓋住畫面 | `renderer.bounds` 的世界尺寸，不是 `localScale` |
| 改好 PPU 後玩家動不了 | `BoxCollider2D.size` 沒跟著改 | `collider.bounds` 與 `renderer.bounds` 一致 |
| 障礙物不擋東西 | `BoxCollider2D.size` 是 (0, 0) | collider 尺寸大於 0，並實測擋得住 |
| 依賴主鏡頭的程式失效 | Camera 沒有 `MainCamera` tag，`Camera.main` 為 null | tag、clear flags，鏡頭範圍包住整關 |
| 玩家卡在牆裡、碰不到目標 | 只檢查座標有值 | 出生點不與實體重疊；用跳躍高度和距離核對每個目標都到得了 |

用程式直接呼叫邏輯函式不等於玩家做得到。回報時分開寫：自動測試、程式模擬、真實鍵盤操作，以及沒做的部分。

## 改了 builder，畫面卻沒變

prefab 由 builder 產生並用版本號決定是否重建時，改了輸出格式要提高版本號，否則舊 prefab 留著，看起來像修正無效。

私人細節：用 `qmd.sh --private` 搜尋「謎題 版面 驗收要求」。
