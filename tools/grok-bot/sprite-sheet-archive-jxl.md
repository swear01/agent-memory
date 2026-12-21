---
title: Grok Bot 4×4 原圖的 JPEG XL 封存
scope: tools/grok-bot
status: verified
created: 2026-10-09
updated: 2026-12-22
tags: [grok-bot, jxl, archive, google-drive, sprite-sheet]
---

# Grok Bot 4×4 原圖的 JPEG XL 封存

## 封存位置與格式

- 只封存 4×4 原始 sprite sheet，放在 Google Drive `<GoogleDrive>/Media/My Draw/Grok Bot Icon/`。舊版 9 隻已歸檔至 `V1/`；新版 10 隻（含 `10-event-bot`）放在 `V2/`，同時保留 `.gif` 與 `.jxl`。
- 封存格式採 JPEG XL 高品質視覺無損：`cjxl <src> <dst> -d 0.8 -e 8 --patches=1`。此設定保留 24-bit 全彩與二次元細線；`--patches=1` 可對 4×4 的重複區塊去重。
- Google Drive 網頁端不原生預覽 `.jxl`，但 macOS Finder／QuickLook 與現代瀏覽器可以看。

## 轉檔與驗證

- 轉檔後以 `djxl` 與 `magick identify` 確認可解碼回 `TrueColor` RGB。上傳後用 `rclone check` 驗證。
- 取原圖前先用 `magick identify` 確認為高解析 `TrueColor`。避開 `decoded/`（從 GIF 解回的 256 色 PNG）與縮小預覽。例如好康 Bot 的 `work/bighead-sheet.png` 只有 800×800，真正的 1254×1254 原圖在 `~/.codex/generated_images/`。
