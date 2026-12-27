---
title: Android 語音輸入：錄音太小聲（UNPROCESSED）、講到一半被停止（WebRTC VAD）、長錄音超過上傳上限（Opus）
scope: tools/android
status: active
updated: 2026-12-28
tags: [android, vad, webrtc, endpointing, transcription, AudioSource, noise-suppressor]
---

## 錄音太小聲，辨識時有時無

- `MediaRecorder.AudioSource.UNPROCESSED` 給的是原始訊號，沒有自動增益，正常距離講話也很小聲。容易被誤認成目標 app 不收文字。先試 `VOICE_RECOGNITION`，失敗才退到 `UNPROCESSED`。增益由廠商決定，各機不同。
- 音量條用峰值加「停留後衰減」，不要用平滑過的 RMS，否則會卡在中段。約 -40 dBFS 算 0、-20 dBFS 算滿格可當起始值，未以真機校準。
- 降噪用 `android.media.audiofx.NoiseSuppressor`，在錄音 session 建立後掛上，先查 `isAvailable()`。

## 講到一半被切掉

- 自寫的能量門檻會把小聲說話判成靜音，噪音底跟著被墊高，一路鎖死到逾時（從程式碼分析得出）。只調 margin、加長 hangover 沒有解決。
- 改用 `gkonovalov/android-vad` 的 WebRTC 版：16 kHz、20 ms frame、`NORMAL` 模式、300 ms silence、50 ms speech。模擬器上能載入並錄音；實機是否完全不再誤切，未驗證。
- **原生庫載入失敗要接 `Throwable`。** `UnsatisfiedLinkError`、`NoClassDefFoundError` 是 `Error`，`catch (Exception)` 接不到。先初始化 VAD 再碰麥克風，失敗就直接報錯。
- **JVM 單元測試載不進 Android `.so`。** 把原生呼叫包成可注入的介面來測錯誤處理；語音判斷只能在裝置上測。

## 長錄音超過 OpenAI 的 25 MB 上傳上限

- 邊錄邊用 MediaCodec 編成 Opus 32 kbps，再用 MediaMuxer 包成 Ogg（minSdk 29），20 分鐘約 5 MB。
- 檔案夠小不代表整段都會辨識。社群回報 `gpt-4o-transcribe` 超過 1500 秒會報錯，約 8–9 分鐘後的文字也可能被截掉。在真機比對結尾文字，會截就分段上傳。
- 用假 PCM 的單元測試驗不到編碼與封裝，要在真機檢查輸出檔。長錄音與音質差異尚未實測。
- `gpt-transcribe` 的 `prompt` 只放錄音的情境（主題、場合），不要重述轉錄任務；不要套 whisper-1 的說明。
