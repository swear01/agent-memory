---
title: "NTU COOL 課堂錄影取 YouTube id 與字幕（LTI 表單法）"
scope: "domains/other"
status: active
confidence: high
updated: 2026-12-20
tags: [ntu-cool, cool-video, youtube, captions, yt-dlp, lti]
---

COOL 模組的影片是 ExternalTool（`cool-video.dlc.ntu.edu.tw/ltiv1p1/launch/videos/<id>`），iframe 跨域讀不到、網路紀錄也看不到。已登入的內建瀏覽器中可行做法（2026-12-20 LSV 65093 實測 8 支）：

1. 在 cool.ntu.edu.tw 同源 `fetch('/courses/<c>/modules/items/<item>')`，DOMParser 取出 `form[action*="cool-video"]`，append 到 body、`target='_self'`、submit。直接重送頁面上已用過的表單會 401（nonce 已用）。
2. 跳到 `cool-video.../courses/<c>/videos/<vid>` 後，`fetch('/api/courses/<c>/videos/<vid>/view')` 回傳 `sourceUri`（YouTube 網址）與 `length`（秒）。未經 LTI 開過的 vid 會 403，所以不能掃描 id，只能逐支 launch。
3. 每支都會換網域，browser_batch 遇到換站就會停；也不要平行執行，逐支 navigate→submit→讀取。
4. 字幕：`yt-dlp --skip-download --write-auto-subs --sub-langs en --sub-format json3`，公開影片不需登入。
