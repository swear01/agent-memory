---
title: "把 agent 回覆唸出來：Google TTS 的選擇、分段停頓與文字清理"
scope: tools/tts
status: active
updated: 2026-12-28
tags: [tts, google-cloud, chirp3-hd, vertex, latex, markdown]
---

# 把 agent 回覆唸出來

2026-11 在 macOS 用 `afplay` 播放、唸中英混合回覆時的實測。

## AI Studio 回 402 時還有兩條路

AI Studio key 回 402 `prepayment credits are depleted`，不代表不能用 Google 的語音。以下走 Google Cloud 帳單，用本機 `gcloud` OAuth 就能呼叫，但要先在專案啟用 API：

| 做法 | API | 合成一小段的時間 |
|---|---|---|
| Cloud Text-to-Speech，Chirp 3: HD | `texttospeech.googleapis.com` | 約 0.8–1.5 秒，語速可直接設到 2.0 |
| Vertex AI，`gemini-3.8-flash-lite-tts`，`global` | `aiplatform.googleapis.com` | 約 1.6 秒 |

- Vertex 很慢時先看區域和模型：`us-central1` 加 `gemini-2.5-flash-tts` 要 4.3 秒，改 `global` 是 3.1 秒。
- 付費方式的差異見 [Gemini key](../llm/gemini-keys-free-vs-vertex.md)。

## 聽起來不自然

- **句子間有奇怪的停頓：** 每換一個音檔就多一段靜音。用較長的段落（第一段約 220 字、之後約 450 字），標題和清單的換行先併成句子，並預先合成後面 3 段。
- **像有好幾個人在講話：** Chirp 3: HD 唸中英混合時被聽出音色不一，可能是聲音漂移，也可能是舊音檔沒停乾淨而重疊（未驗證）。`cmn-TW-Wavenet-A` 較固定，但聽的人仍覺得 Chirp 好聽；先讓使用者試聽再換。
- **暫停後停不掉：** 對已 `SIGSTOP` 的播放程序送 `SIGTERM`，要等它恢復才會處理。用 `SIGKILL`，或先送 `SIGCONT`。

## 長回覆

- 不要設字數上限再補一句「其餘請看螢幕」，聽的人會以為壞了。整篇分段唸完，只預先合成幾段，中途停止才不會浪費額度。
- 切句時避開小數點（`308.94`）、檔名（`main.v`）、頁碼（`p. 3`）和編號（`1.`）。
- 備援的 `say` 也要逐段餵，整篇放進參數會碰到 `ARG_MAX`。

## 清理 Markdown 與 LaTeX

- 沒處理的 `$` 會被唸成「美元」。短公式轉成口語，長公式略過，`\$100` 才保留成金額。
- LaTeX 指令要比對完整單字：直接取代 `\le` 會把 `\leftrightarrow` 變成「小於等於 ftrightarrow」。
- 清 HTML 標籤時不要誤刪 `x < 5 且 y > 3`；只在表格列處理 `|`，保留 `|S|`。
- 行內程式碼裡的 `$VAR` 不是公式，先把程式碼抽出來再清 LaTeX。
- 驗證：拿一篇真實的長回覆，清理後殘留的 `$`、反斜線指令、箭頭和空括號應為 0。

## 語音輸入錄到朗讀聲

事後比對「新輸入和剛唸過的內容重合度」會誤擋引用原文的訊息。要在錄音那一刻暫停播放，見 [CoreAudio 麥克風偵測](../macos/coreaudio-mic-in-use-by-app.md)。
