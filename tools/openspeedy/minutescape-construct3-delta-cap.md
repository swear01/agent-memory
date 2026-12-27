---
title: "Construct 3／NW.js 遊戲用 OpenSpeedy 加速：兩種時鐘與步進上限（Minutescape）"
scope: tools/openspeedy
status: active
updated: 2026-12-28
---

# Construct 3／NW.js 遊戲用 OpenSpeedy 加速：兩種時鐘與步進上限（Minutescape）

Steam Minutescape（App 3327170，NW.js 0.100.1／Construct 3）與 OpenSpeedy 3.3.20 實測。

## 先分清注入與實速
- DLL 路徑、`OpenSpeedy.<pid>` 的 enable byte、`bridge64.exe GETSPEED` 分別證明已注入、已啟用、共享倍率，都不證明遊戲真的變快。用獨立牆鐘和遊戲內時間交叉量測。
- 依名稱套用時每秒會重套，單獨 DISABLE 某個 PID 可能馬上被蓋回。
- `requestAnimationFrame` 與 `performance.now()` 的倍率可能不同：只掛 renderer 時 rAF 可能 1×、perf 約 10×，掛全部程序時兩者都加速。用固定的原始時間差當「中斷」門檻會誤判，25× 時 300 ms 的真實畫格間隔就是 7500 ms。

## 為什麼不夠快
- Construct 用 rAF timestamp 算 `_MeasureDt`，丟棄大於 0.5 秒的值，其餘限制在 1/30 秒，再乘 `_timeScale`。
- 修法是把一次原始時間差分成多個原尺寸步進（有預算上限），只繪製一次。不要加大單步 dt，會改變碰撞。
- 一次完整 Tick 約 0.59 ms 時，100× 每秒要 3,000 個 Tick，超過單執行緒能力；實測有效值約 42×。背景粒子可每批只更新一次，碰撞與技能仍逐步算。
- WebAudio 時鐘可當真實時間參考，但會停頓後跳動，也可能和被加速的 perf 同斜率。真正的長暫停不要追回積壓。

## 背景與實例
- 啟動時隱藏、visibility 切換、Chromium 停止 rAF 要分別處理。背景可用單一 timeout，完成才排下一個；切換時清掉計時器和 `_dt1`。失焦但可見時實測約 9.95×，最小化未驗證。
- `second instance exiting (window stays hidden)` 表示已有實例，從托盤顯示或退出舊的。
- 遇到 `WinError 225` 或 `Not Injected`，分開確認 bridge、GUI、DLL 映射與遊戲。檔案補回不代表注入恢復。

## 改遊戲邏輯時
- 讀物件實際的邊界與尺寸，不用固定 layout 值。拖曳用 canvas 座標差換算，不要用 `Touch.SpeedAt(0)×dt`，兩個時鐘的倍率可能不同。

私人細節：用 `qmd.sh --private` 搜尋「Minutescape 補丁」。
