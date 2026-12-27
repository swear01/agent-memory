---
title: itch.io 分頁 favicon 取自封面中央；Godot 網頁版的 embed 尺寸
scope: tools/itch
tool: Godot
status: active
created: 2026-10-20
updated: 2026-12-28
tags: [Godot, itch.io, HTML5, favicon]
---

# itch.io 分頁 favicon 與 Godot embed 尺寸

- 分頁 favicon 是封面中央方塊縮成 32×32（`/32x32%23/`），沒有獨立欄位。封面中央 500×500 要放得下可辨識的 icon。
- 封面、背景圖與主題欄位見 [頁面圖片與主題](page-images-and-theme-fields.md)。
- Godot 網頁版的 embed 寬高設成專案 viewport 大小，搭配 `canvas_items` + `expand`。
