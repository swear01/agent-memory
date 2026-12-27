---
title: Playwright 截圖比對差幾像素：更新基準前，先用 main 的舊基準證明這台機器和 CI 一致
scope: tools/browser
status: active
updated: 2026-12-28
tags: [playwright, snapshot, visual-regression, ci]
---

# 重新產生 Playwright 基準截圖

- **先在 main 上用舊的基準截圖跑同一個測試。** 通過，代表本機的字型和渲染跟 CI 一致，可以在本機更新；不通過才換到和 CI 相同的環境。
- **把像素差算到剛好相符，別忘了匯出倍率。** 實例：圖高了 16px = 標題行高多 4px × 兩個標題 × 2 倍解析度。算不出來的差異當成回歸來查。
