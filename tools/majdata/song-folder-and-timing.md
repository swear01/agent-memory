---
title: "Visual Maimai 開了音樂但譜面空白、BPM/offset 是預設值：要用 Import maidata"
scope: tools/majdata
status: active
confidence: high
updated: 2026-12-28
tags:
  - majdata
  - visual-maimai
  - maidata
  - audio-video
  - bpm
---

- **開了音樂但譜面沒匯入、BPM/offset 變預設。** 歌曲同層放 `maidata.txt`、`track.mp3`（或 Visual Maimai 可開的 track.ogg）、`bg.png` 及可選無音訊 `pv.mp4`。Visual Maimai Open 要選 track，既有譜面用 File → Import maidata，儲存前讀 UI 值；新建空 `chart.json` 不能證明匯入成功。
- 用裁切後的音訊重新量 `&first`（秒），別鎖到片頭瞬音，要對穩定拍點；起始 timing row 以它為準。每個 `&inote_*` 起首顯式寫 `(BPM)`，仍保留 `&wholebpm`。
- **`max() iterable argument is empty`**：空譜面第一拍要留一個合法 placeholder `1`，終點 `,,,E`；匯入成功後真正寫譜時可移除。
