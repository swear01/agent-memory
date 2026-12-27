---
title: Grok Bot 頭像動畫：角色與畫格設計，以及 4×4 sprite sheet 用 JPEG XL 封存
scope: tools/grok-bot
status: active
updated: 2026-12-28
tags: [grok-bot, gif, avatar, animation, sprite-sheet, jxl, archive]
---

# Grok Bot 頭像動畫的設計與封存

## 角色與畫格

- 先看 48／72 px 圓形預覽，確認臉、手或道具可辨認，動作幅度足夠。
- 逐格重畫會使臉、手與道具的位置或比例漂移。同一原畫分層變換較容易控制：沿用同一張頭部底圖穩定臉與帽子，只把道具分格，再蓋回去。
- 循環動作要讓閉合點落在自然的靜止姿勢，不要倒播。例如「左邊接書、翻頁、右邊送出」要在空手姿勢閉合，否則書會從右邊回來。檢查最後一格到第一格、總時長與一般相鄰格。
- 多個前景遮罩先各自 source-over 形成 alpha 聯集，避免反向 compound path 在交界挖出透明洞。用最終 GIF 解碼確認顏色、遮罩、時長與圓形裁切。
- 可用的規格：512×512、16 張不同畫格、2.8 秒無限循環。

## 原圖用 JPEG XL 封存

- 只封存 4×4 原始 sheet 與最終 `.gif`，中間產物不留。
- 高品質視覺無損：`cjxl <src> <dst> -d 0.8 -e 8 --patches=1`。保留 24-bit 全彩與二次元細線；`--patches=1` 可對 4×4 的重複區塊去重。
- 取原圖前先用 `magick identify` 確認是高解析 `TrueColor`。避開從 GIF 解回的 256 色 PNG 與縮小預覽：工作目錄裡的 sheet 可能只有 800×800，真正的原圖（例如 1254×1254）在生成工具自己的輸出目錄，Codex 是 `~/.codex/generated_images/`。
- 轉檔後以 `djxl` 與 `magick identify` 確認可解碼回 `TrueColor` RGB。上傳後用 `rclone check` 驗證。
- Google Drive 網頁端不預覽 `.jxl`，macOS Finder／QuickLook 可以看。

私人細節：私人庫 `tools/grok-bot/avatar-style-and-archive.md`
