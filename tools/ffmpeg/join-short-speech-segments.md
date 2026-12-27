---
title: ffmpeg 接合大量短語音段：避免重複與被刪掉的內容
scope: tools/ffmpeg
status: active
updated: 2026-12-28
tags: [ffmpeg, concat, silenceremove, ffprobe, tts, narration]
---

# ffmpeg 接合大量短語音段

適用：把數十個短語音段修掉靜音後接成一支旁白。

- **成品變長、內容重複：** 在 `filter_complex` 的 `concat` 裡重複使用同一個 `[gap]` 靜音標籤，40 秒變成 116 秒。靜音間隔改成輸出檔案，用 concat demuxer 接合。
- **成品少掉大半內容：** `silenceremove` 誤用 `stop_periods=1`。只用 `start_periods`，尾端反轉後再修一次（未逐字驗證，門檻依素材調整）：`silenceremove=start_periods=1:start_threshold=-42dB,areverse,silenceremove=start_periods=1:start_threshold=-42dB,areverse`
- **混進舊段落：** 段落資料夾沒清空，上次較多的段被一起接進來。
