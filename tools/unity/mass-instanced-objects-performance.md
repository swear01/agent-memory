---
title: Unity 畫數十萬個可移除物件：連續移除時卡頓的原因與實測差距
scope: tools/unity
status: active
updated: 2026-12-28
tags: [Unity, URP, instancing, IL2CPP, GraphicsBuffer, LOD, fps, 卡頓]
---

實例：Unity 6000.6、URP、Apple Silicon，30 萬條物件堆成一座山，玩家逐條移除，上方的會塌落。數字只供比較前後差距。

- **移除物件時卡頓。** 兩個原因要一起修，之後連續移除時 44 → 98 fps，最慢一幀 218 → 16 ms：
  - CPU：每次移除掃過全部物件。改成只查附近的物件，並和全掃描的舊方法對答案。
  - GPU：每次移除對約 19 MB 的 instance buffer 做上百次小更新。改成另一張約 37 KB 的「已移除」表，每幀最多上傳一次，由 shader 判斷。
- 大量 C# 迴圈改用 IL2CPP 建置，掃描快數倍。一次清掉大量物件時，把多次全掃描合成一次。
- 陰影用簡化網格；由近到遠畫，被擋住的像素不用算光照；依距離換網格段數（10／5／3 段：45 → 57 fps）。
- 遊戲回報的 GPU 時間可能和實測 fps 矛盾，不可信。

網頁版另見 [Unity WebGPU](webgl-browser-runtime-errors.md)。
