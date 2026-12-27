---
title: "macOS：判斷哪個 App 正在用麥克風，朗讀時避免蓋過人聲"
scope: tools/macos
status: active
updated: 2026-12-28
---

# macOS：判斷哪個 App 正在用麥克風，朗讀時避免蓋過人聲

2026-11 實測。用 CoreAudio 的程序層級查詢（`kAudioHardwarePropertyProcessObjectList` → `kAudioProcessPropertyIsRunningInput`，需要 macOS 14.2 以上），不要用全域狀態，它會被背景 WebRTC 或 Siri 干擾。

- **不要在播放入口用「現在麥克風有開」推定它是常駐的。** 使用者可能在語音合成期間或切換片段時剛按下語音鍵，會被誤判成常駐麥克風而停用暫停。
- 播放前先等麥克風空閒（防抖約 0.25 秒）再啟動 `afplay`／`say`。常駐狀態要跨片段傳遞，一偵測到空閒就重設。
- 等待可以設逾時，但確定是目標 App 在錄音時，不要因逾時搶播。
- 新一輪回覆要不要打斷舊語音，看停止動作掛在哪個 hook：掛在送出 prompt 時會立刻停；掛在回覆完成時，舊語音會播到新語音開始。

私人細節：用 `qmd.sh --private` 搜尋「Antigravity 各機設定」。
