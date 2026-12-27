---
title: Azure TTS 唸中英夾雜講稿：分語言合成再接起來
scope: tools/media
status: active
updated: 2026-12-28
tags: [azure, tts, ssml, zh-TW, multilingual]
---

**症狀。** 請求回 HTTP 200，但音訊只到約 4 秒就停住，直到逾時；同頁改成純文字就完整。加長 timeout 沒用，也不是額度問題。

**原因。** 單語聲音（如 `zh-TW-YunJheNeural`）不支援 `<lang>`，在裡面放 `<lang>` 加 `<phoneme>` 會讓串流中途停住，而不是回錯誤。

| 做法 | 結果 |
|---|---|
| 單語中文聲音＋`<lang>`／`<phoneme>` | 200 但音訊截斷 |
| `<phoneme alphabet="sapi">` 自己猜拼音 | 回 400，正確格式未查出 |
| 只用一個多語聲音（`en-US-AndrewMultilingualNeural`） | 完整，但中文口音聽者無法接受 |
| 同一份 SSML 內切換兩個 `<voice>` | 每次切換都有長停頓 |
| **中英分段各自合成，修掉頭尾靜音後接起來** | 可用；中文 YunJhe、英文 Andrew，段間約 35 ms |

- 英文段用規則自動切（所有拉丁字母詞），人工詞表會漏。
- 只有標點或很短連接詞的段併入相鄰段；單獨送會拿到 0 byte 音訊。
- 以音訊長度驗收，不看 HTTP 狀態：每段大於 0，整頁長度與字數相稱。

講稿來源見 [講稿與發音](tts-script-source-and-pronunciation.md)，接音檔見 [短語音接合](../ffmpeg/join-short-speech-segments.md)。
