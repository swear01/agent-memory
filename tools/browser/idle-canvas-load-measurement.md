---
title: 量網頁遊戲閒置時的繪圖負載：整機 GPU 使用率分不出差異，headless 幀率偏低
scope: tools/browser
status: active
updated: 2026-12-28
tags: [canvas, requestAnimationFrame, playwright, headless, gpu]
---

# 量網頁遊戲閒置時的繪圖負載

Apple Silicon Mac、Playwright headless Chromium 實測。

- **不能用：整機 GPU 使用率。** 各狀態都是 10–13%，分不出差異。
- **能用：** 每個畫面停 5 秒，記 rAF 次數、合成幀數、renderer 與 GPU process 的 CPU（標題動畫 11.7 rAF/s、renderer CPU 24%；其他畫面 0 與約 0.1–0.3%）。
- **headless 幀率偏低。** 空迴圈也只有約 16–20 fps，桌面的實際負載會更高。
- **headless 測不到「分頁隱藏」。** 開另一個分頁後，原頁仍回報 `visible`，rAF 照跑；要用有視窗的瀏覽器。
- 先確認量的是正確的副本，見 [本機預覽](../web/local-preview-serves-old-copy.md)。
