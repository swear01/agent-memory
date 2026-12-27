---
title: "PiliPlus 海外播放卡頓：緩衝上限與設定"
scope: tools/piliplus
status: active
updated: 2026-12-28
---

# PiliPlus 海外播放卡頓：緩衝上限與設定

匯入設定檔會取代整個 `setting`/`video`。先匯出目前設定作備份，在它上面修改，保留其他設定。

## 卡頓根因（官方原始碼 2.1.6.x）

- `Pref.initBuffer` 實際緩衝 = min(`bufferSize` MB, `bufferSec` × 倍速)；預設 4MB / 16s。1080p 時 4MB 只約 10 秒內容，2 倍速只剩約 5 秒實際時間。
- 預設 `preferCodecs` 是 `[AVC, AV1]`，AVC 位元率最高。
- 海外單連線測速（一次性）：熱門影片 aliov 約 8 MB/s、cosov 約 9 MB/s。
- 冷門影片所有節點約 0.2–1 MB/s；大陸 ali 偶爾 3 MB/s 但會失敗；hwov、hk_bcache、08c 連線失敗，akamai 403。冷門影片是回源慢，換 CDN 效果有限。

## 建議設定

- `bufferSize: 64.0`、`bufferSec: 60.0`、`preferCodecs: ["AV1","HEVC","AVC"]`（前提是裝置可硬解 AV1）。CDN 保持 `aliov`。
- 只驗證了設定檔本身；裝置匯入與實際播放未驗證。
- 根治需上游多線程分片下載功能，即 PR #3223「线程撕裂者」；撰寫時尚未合併。

私人細節：用 `qmd.sh --private` 搜尋「PiliPlus」。
