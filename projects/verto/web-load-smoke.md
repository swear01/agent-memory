---
title: Verto WebLoadSmoke.cjs 的檢查陷阱
scope: projects/verto
status: verified
updated: 2026-12-22
tags: [Verto, WebGL, Playwright, WebLoadSmoke]
---

- 內建瀏覽器 pane 的 computer `key` 是瞬間按放，Unity 常收不到走路；驗證走路用 Playwright `keyboard.down/up`（`WebLoadSmoke.cjs`）。
- 標題畫面被選中的圖示與斗篷同色；若按鍵被吞，往右鍵會移動選單光標，像素位移檢查會誤判通過。要像 `DemoWebSmoke.cjs` 一樣按 Enter（最多 3 次）並等 `phase-map-result` 事件，確認 level1 真的載入。
- 用「新出現像素平均 x − 消失像素平均 x」量位移是錯的：位移 d 小於 sprite 寬度 w 時結果恆等於 w，1px 也會過。改比較兩張畫面所有斗篷像素的 centroid（Verto 關卡沒有同色 UI）；實測 250 ms 往右約 88 CSS px（22 native px）。
- Phase 模板載入失敗時也會隱藏 `#loading`，原因寫在 `#error`；載入後要先斷言 `#error` 隱藏，否則壞掉的部署會晚 9 秒才以誤導訊息失敗。HTTP 404 不會觸發 Playwright `requestfailed`。
- 霓虹美術把骨白斗篷換成粉紅兜帽＋紫色身體後，`WebLoadSmoke.cjs` 改用 sprite 身體色 `3b2a78`、`261a52`、`4a3a92`、`2c2160`（`PhasePixels.Sprite` 的 c、d、b、B）找玩家；這些顏色遊戲其他地方都沒用，標題畫面也沒有。`DemoWebSmoke.cjs` 仍用舊斗篷色。
