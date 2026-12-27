---
title: PDF 旁白影片：整頁字幕蓋住投影片、ElevenLabs 預設聲音沒有中文、重做會重新計費
scope: tools/media
status: active
updated: 2026-12-28
tags: [ffmpeg, tts, elevenlabs, srt, narration]
---

- **成片比各頁音訊總和長，和字幕對不上。** 靜態圖片段比音訊長，每段用 `-t <ffprobe 量的音訊長度>` 限制。
- **整頁講稿當一條字幕燒進畫面會蓋住投影片。** 原 SRT 保留，另產生一份按句切開、依該頁音訊時間分配的 SRT 來燒。
- **ElevenLabs 帳號預設的聲音都標 `language=en`。** 中文旁白從 voice library 找，例如 `language=zh`、`accent=taiwan mandarin`。別人分享的聲音要先加入自己的 collection 才能用；回 402 `payment_required` 是該聲音要付費訂閱。
- 字數只能粗估長度：相近的約 3,200 字講稿，ElevenLabs 做出 9 分 48 秒，Azure（rate +4%）做出 6 分 31 秒。
- 改聲音或語速會讓全部頁重新計費；只想改節奏就用 `atempo` 處理既有音檔，並重算 SRT。

讀法見 [講稿與發音](tts-script-source-and-pronunciation.md)。
