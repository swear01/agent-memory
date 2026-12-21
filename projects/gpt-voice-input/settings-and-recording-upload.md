---
title: gpt-voice-input 設定與錄音上傳的已知問題
scope: projects/gpt-voice-input
status: active
updated: 2026-12-22
tags: [gpt-voice-input, android, settings, auto-stop, opus, upload, transcribe]
---

# gpt-voice-input 設定與錄音上傳的已知問題

## 離散 Auto Stop 設定顯示 OFF（不可用浮點精確比對）

- 症狀：設定頁顯示 OFF，但錄音仍按約 1.8 秒等待。根因：SettingsStore 將 autoStopSeconds 存為 Float，1.8 秒讀回約為 1.799999952。RecognitionActivity 仍按此值等待約 1.8 秒，但 SettingsActivity 用 Double 的 `options.indexOf` 精確比對，找不到便顯示 OFF。
- 只開設定頁不會關閉功能；在錯誤的 OFF 顯示下按 Save 才會把 OFF 寫回。
- 離散選項應持久化為整數毫秒或穩定 step 索引，明確區分 OFF。
- 遷移舊 Float 時先讀取原型別並正規化，不可直接對舊 key 呼叫 getInt。
- 此專案要求 0.0 遷移為 OFF，損壞值回到預設 1.8 秒；不能讓未知值靜默變成 OFF。
- 驗證須涵蓋每個選項重新開啟、舊值遷移、匯入、只開頁面不改值，以及重新開啟後儲存不誤關閉。
- 未驗證。

## 錄音上傳改 Opus 32 kbps、上限 20 分鐘（長錄音截斷未驗證）

- 症狀：原本每段錄音寫死 120 秒上限；48 kHz WAV 約 4 分 20 秒就會碰到 OpenAI 的 25 MB 上傳限制。
- 做法：改用 MediaCodec Opus 32 kbps + MediaMuxer Ogg，邊錄邊壓，20 分鐘約 5 MB；上限改為 20 分鐘，minSdk 26 → 29。
- 使用者的決策與理由：只有自己用，不考慮舊手機；流量越低越好，選 Opus 32 kbps 而非無損或 48 kbps；不要分段上傳，設 20 分鐘上限就好。
- 未驗證：
  - 真機上的 Opus 編碼與 Ogg 封裝輸出；單元測試只用假的 PcmSink。
  - gpt-transcribe 對 10～20 分鐘音檔的表現。OpenAI 沒寫長度上限，但社群回報 gpt-4o-transcribe 超過 1500 秒會報錯，且約 8～9 分鐘後的文字會被截掉。使用者接受這個風險；若真機實測確認會截，再改成分段上傳。
  - Opus 和 WAV 的辨識品質沒有做 A/B 比較。
