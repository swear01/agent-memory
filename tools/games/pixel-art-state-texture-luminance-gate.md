---
title: 像素材質的開關狀態看不出差別：亮度門檻與連接材質
scope: tools/games
status: active
updated: 2026-12-28
tags: [minecraft, pixel-art, texture, luminance, image-generation]
---

# 像素材質的開關狀態看不出差別

- 從同一張底圖用遮罩派生兩個狀態，比較發光核心的平均線性相對亮度 `Y`，不要比 RGB 總和。
- 設雙向門檻，不要只檢查誰比較亮。一組可用的起點：inactive ≤ 0.10、active ≥ 0.35、比值 ≥ 3.0。數值通過但實機仍難分，就退回重做。
- 連接材質（connected textures）由最終的兩張原圖各自產生，否則遊戲裡仍是舊素材。

私人細節：用 `qmd.sh --private` 搜尋「終端機介面與貼圖的決定」
