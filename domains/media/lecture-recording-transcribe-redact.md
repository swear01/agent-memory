---
title: "長錄影轉逐字稿、剪掉不該外流的段落與合併"
scope: domains/media
status: verified
updated: 2026-12-28
---

# 長錄影轉逐字稿、剪掉不該外流的段落與合併

## 雲端轉錄

- mono 16 kHz、每段 1200 秒、48 kbps mp3（約 7 MB），平行送 OpenAI `/v1/audio/transcriptions`（`model=gpt-transcribe`、`response_format=text`，用 `--form-string prompt=` 帶專有名詞）。2.7 小時約 0.73 USD、約 2 分鐘。
- 使用者要逐字稿時，不能用抽畫面摘要代替。
- 含私人對話的錄音不要上傳，改本機辨識。

## 本機辨識（macOS 26+）

- Swift `Speech` 的 `SpeechTranscriber` + `SpeechAnalyzer`，免下載。先看 `installedLocales`；`attributeOptions: [.audioTimeRange]` 取逐字時間。中英混雜專有名詞不準，只適合找切點與查漏音。

## 去除麥克風旁音

- OBS 把會議音訊和麥克風混成單聲道時，左右相減分不開。看每分鐘音量百分位判斷麥克風何時開著（底噪約 -50 dB 對靜音約 -85 dB）。
- 旁音比講者小約 20 dB 時 `agate` 仍會漏。改用 20 ms 音框，200 ms 視窗內至少 3 框高於 -25 dB 才算講者，前留 0.12 秒、後留 0.22 秒，其餘降 50 dB，剩下的用逐字時間靜音。講者說話時可能仍有殘音，交付時說明。

## 合併

- 剪掉斷線段前確認後面有重講。
- 重新轉錄成品，搜私人關鍵字確認沒有漏剪。

## 交給 Antigravity 讀逐字稿

- `open -a Antigravity <folder>` 不會切換 workspace；要在下拉選單 New Project → Add Folder。
