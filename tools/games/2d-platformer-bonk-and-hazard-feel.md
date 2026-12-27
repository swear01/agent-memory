---
title: 2D 平台遊戲手感：撞頭後的懸停與尖刺 hitbox
scope: tools/games
status: active
updated: 2026-12-28
tags: [platformer, game-feel, hitbox, celeste]
---

# 2D 平台遊戲手感：撞頭後的懸停與尖刺 hitbox

## 撞頭後像直接掉下來、失去前進感

- 撞到天花板時只把 `vy` 歸零。Celeste 的對應值：`UpwardCornerCorrection = 4`、`CeilingVarJumpGrace = .05`。
- 仍覺得突兀時，暫停重力約 0.1 秒（60 fps 約 6 幀），期間保持 `vx`。只在上升中撞擊時觸發，跳躍高度不變。
- 撞頭時結束「按住跳得更高」的計時，否則早撞會黏在天花板。
- 起跳、落地、換房時把懸停計時清零，否則走下平台邊緣或進下一房會漂浮。
- 測試要用「剛起跳就撞」的情況，量撞擊到首次下落之間的幀數，再改回舊行為確認測試會失敗。撞擊那幀 `vx` 可能仍在加速，斷言用 `>=` 前一幀。

## 尖刺 hitbox

- Celeste Classic 的尖刺 hitbox 是 3 px（右、下）或 2 px（左、上），只在玩家朝尖刺移動或速度為 0 時致命（CC Wiki「Spikes」，二手來源）。
- 整格都有刺的方塊，可只讓每面一條 1 px 的帶致命，角落內縮 2 px。出生點驗證、換房進入點搜尋要和死亡判定共用同一個範圍函式。
## 關卡裡的擋塊

- 沒有刺的擋塊放在跳躍弧線上會變成天花板：撞頭後跳得較矮，原本該打到「錯誤跳法」的雷射反而從頭上過去。要阻擋走法時用碰到就死的方塊。

私人細節：用 qmd.sh --private 搜尋「head bonk」
