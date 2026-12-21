---
title: Godot 網頁匯出到 itch.io 的設定與頁面細節
scope: tools/itch
tool: Godot
status: active
created: 2026-10-20
updated: 2026-12-22
tags: [Godot, itch.io, HTML5, SharedArrayBuffer, favicon, macOS, quarantine, ImageMagick, SVG]
---

# Godot 網頁匯出到 itch.io 的設定與頁面細節

- 分頁 favicon 是封面中央方塊縮成 32×32（`/32x32%23/`），沒有獨立欄位。封面中央 500×500 要放得下可辨識的 icon。
- 頁面背景圖：`POST /dashboard/upload-image?game_id=<id>` 上傳，主題欄位與 `layout[bg2_alpha]` 見 `agent-publishing-unity-webgl.md`。
- Godot 網頁版用 `variant/thread_support=false` 時不需要 SharedArrayBuffer。embed 寬高設成專案 viewport 大小，搭配 `canvas_items` + `expand`。
- Godot 4.7 匯出 macOS universal 或 arm64 時，`project.godot` 的 `[rendering]` 要加 `textures/vram_compression/import_etc2_astc=true`，否則匯出設定錯誤。
- ad-hoc 簽章、未公證的 Mac 版，安裝說明要寫：到「系統設定 → 隱私權與安全性」按「強制打開」，或執行 `xattr -dr com.apple.quarantine`。
- ImageMagick 轉含 `<mask>`／`clipPath` 的 SVG 會變成一片白。改用 headless Chromium（Playwright `setContent` + `screenshot`）。
