---
title: "NTU COOL 唯讀查詢：AppleScript 逾時、更新檔位置與課堂錄影字幕"
scope: domains/ntu
status: active
updated: 2026-12-28
tags: [ntu-cool, canvas, api, applescript, discussion, announcement]
---

適用：使用者同意讀取他已登入的瀏覽器。不要搬 cookie。

- **AppleScript 執行 JavaScript 逾時**：背景分頁會卡住，看起來像功能被關閉，換成開著的分頁即可。第一次也可能在等自動化權限或「允許 Apple 事件執行 JavaScript」。
- **下載只有約 2 KB**：直接 `curl` 拿到的是登入頁。改從已登入的分頁抓，並核對 API 回報的 `size`。
- 讀不到頁面時不要改用全螢幕截圖，會拍到其他視窗的私人內容。要截圖只截瀏覽器視窗。
- 學生帳號讀課程 Files 列表可能回 403。改看作業頁的說明與 Revision history；更新檔的連結和改動摘要常只寫在那裡，不一定另發公告。

上傳與繳交見 [NTU COOL API](ntu-cool-api-access.md)。

## 課堂錄影取 YouTube id 與字幕

COOL 模組的影片是 ExternalTool（`cool-video.dlc.ntu.edu.tw/ltiv1p1/launch/videos/<id>`），iframe 跨域讀不到，網路紀錄也看不到。在有權限的課程、已登入的瀏覽器中（2026-12-20 實測 8 支）：

1. 同源 `fetch('/courses/<c>/modules/items/<item>')`，DOMParser 取出 `form[action*="cool-video"]`，append 到 body、`target='_self'`、submit。重送頁面上已用過的表單會 401（nonce 已用）。
2. 跳到 `cool-video.../courses/<c>/videos/<vid>` 後，`fetch('/api/courses/<c>/videos/<vid>/view')` 回傳 `sourceUri`（YouTube 網址）與 `length`（秒）。未經 LTI 開過的 vid 會 403，只能逐支 launch。
3. 每支都會換網域，批次瀏覽工具會停；不要平行，逐支 navigate→submit→讀取。
4. 字幕：`yt-dlp --skip-download --write-auto-subs --sub-langs en --sub-format json3`，公開影片不需登入。
