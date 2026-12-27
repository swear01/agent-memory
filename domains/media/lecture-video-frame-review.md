---
title: "課堂錄影講義與雙語字幕：誤判的衝突、截到空白板書與字幕 cue 對齊"
scope: domains/media
status: active
updated: 2026-12-28
tags: [lecture-notes, youtube, yt-dlp, ffmpeg, captions, review]
---

- 頁碼歸屬與黑板內容要看畫面確認，自動字幕會錯（例：9 聽成 5）。
- 「口述 vs 講義衝突」多半是誤判：兩個數字其實指不同東西（不同節點、不同段落）。先看清楚再寫衝突。
- 抽畫面輸出用 PNG。ffmpeg 輸出 JPG 可能因 mjpeg「Non full-range YUV」失敗。
- 每部影片派一個審稿 agent，產出修正版和附證據秒數的修改表。主 agent 抽查證據圖再合併。
- 審稿 agent 可能刪掉範圍外的列，或改變欄位型別（例如把頁碼清單寫成整數）。合併腳本要補回並正規化。

工具：

- 依畫面變化自動截圖的工具可能只截到空白板書，漏掉後來寫完的內容（`course2md` 預設設定遇過，`analysis-video` 同片完整）。先用一小段有板書的影片試，再跑整門課。
- NotebookLM 直接匯入 YouTube 時主要讀字幕，看不到影片上的公式和圖。

取得臺大 COOL 錄影的影片與字幕見 [NTU COOL 錄影](../ntu/ntu-cool-readonly-query.md)。

## 雙語字幕翻譯

- 原文 cue 的 ID 與起迄時間不動。按最多 60 個 ID 一批的 JSON map 翻譯，驗證 ID 完整、譯文非空、時間一致。
- 閱讀版才按語意合句，每句用 `source_cue_ids` 回指原 cue。聽不清就標出來；自動字幕不要標成人工逐字校正。
- PDF 抽字可能遺失底線，指令名對渲染後的頁面查。
