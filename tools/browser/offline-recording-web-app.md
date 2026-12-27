---
title: "離線口說練習網頁：Gemma 音訊評語不可信、headless getUserMedia 逾時、localStorage 被舊分頁蓋掉"
scope: tools/browser
status: verified
updated: 2026-12-28
---

# 離線口說練習網頁：Gemma 音訊評語不可信、headless getUserMedia 逾時

- ASR 成功、靜音檢查或模型收到音訊都不是發音評分。Gemma 音訊 extractor 預設截 30 秒；靜音控制組可能產生幻覺評語，要放對照。
- headless Chromium 可能在 `getUserMedia` 逾時，屬環境問題，不是頁面錯誤。
- 直接改 `localStorage` 會被舊分頁 `pagehide` 寫回的記憶體版本蓋掉。先匯出備份、重載新版，再用頁面自己的匯入功能，同時更新 JS state、IndexedDB 與畫面。
