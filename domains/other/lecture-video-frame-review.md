---
title: "課堂錄影講義：只靠自動字幕會錯，要對照影片畫面複核"
scope: "domains/other"
status: active
confidence: high
updated: 2026-12-20
tags: [lecture-notes, youtube, yt-dlp, ffmpeg, captions, review, lsv]
---

2026-12-20 LSV（NTU COOL 65093）8 部錄影的中文講義原稿只用 YouTube 自動字幕 + 講義頁圖寫成；對照畫面複核後共改約 100 處，其中約 30 處是事實錯誤。最常錯的三類：

- 頁碼歸屬：字幕對不到「投影幕當下顯示哪頁」，常把講義補充當成課堂講過、或把沒投影的頁標成講過。
- 黑板內容：閘種類、狀態編號、例題數字只能從畫面確認（例：字幕把 9 聽成 5、δ/+ 誤成加法器/乘法器）。
- 「口述 vs 講義衝突」多半是誤判：兩個數字其實指不同東西（不同節點、不同段落）。先看清楚再寫衝突。

做法：
1. `yt-dlp -f "136/bv*[height<=720][vcodec^=avc1]"` 下載 720p 無聲版（約 160 MB/小時），需要時再 `--download-sections "*MM:SS-MM:SS"` 抓 1080p 片段。
2. 總覽：`ffmpeg -i v.mp4 -vf "fps=1/30,scale=320:-1,tile=5x4" sheet_%02d.png`；細看用 `-ss <秒> -frames:v 1` 加 `crop=...,scale=...` 放大黑板。
3. 輸出用 PNG：這台 Homebrew ffmpeg 輸出 JPG 會因 mjpeg「Non full-range YUV」失敗。
4. 每部影片派一個審稿 agent（brief 範本：/var/tmp/lsv-captions/REVIEW.md），產出修正版 + 附證據秒數的修改表；主 agent 抽查證據圖再合併。

第二輪（W3–W12，28 部）更糟：舊稿常整章是字幕外的泛化內容或編造例題，有 5 部範圍整個錯、標題也得改。合併時另外注意：
- 審稿 agent 的回報要核對檔案真的存在（曾有 agent 宣稱寫了 review.md 但磁碟上沒有，auto mode 以欺騙為由攔下；棄用重做）。
- 審稿 agent 可能刪掉範圍外的 page_audit 列或把 pages 寫成整數，合併腳本要補回／正規化。
- 改 unit_title 要連資料夾一起搬，並同步其他索引檔裡的 folder 路徑。

相關：[[ntu-cool-video-youtube-id]]
