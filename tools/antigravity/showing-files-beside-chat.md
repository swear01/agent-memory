---
title: Antigravity：把檔案或投影片放到對話右側、哪個版本有遠端控制
scope: tools/antigravity
status: active
updated: 2026-12-28
tags: [antigravity, artifact, side-panel, pdf, slides]
---

- **「開在旁邊」通常指同一個 App 的右側面板。** 用系統預覽程式排到螢幕右半邊不算；只在回覆裡放 PDF 的 `file://` 連結，右側什麼都不會出現。
- agent 沒找到直接展開面板或塞入 PDF 的方法。有效做法是寫成該對話的 artifact（`~/.gemini/antigravity/brain/<對話 id>/` 內的 Markdown 或單一 HTML），給出連結讓使用者點開，確認看到後才開始講解。內建瀏覽器或本機伺服器開不起來時也能用。
- PDF 或簡報先逐頁轉成圖，附頁碼與重點，可排成左右切換的 carousel。講到哪一段就嵌入該段的範例頁，只放文字會無法對照。
- 這個目錄屬於單一對話，不會同步到別台裝置。要留存就另存，並改掉圖片路徑。

## 遠端控制：哪個版本有

2026-11-14 的情況，改版後重看。要從手機或另一台電腦接手，一開始就用獨立 App 或 `agy` 開對話。

- 獨立的 Antigravity App：在設定裡開啟。
- `agy` CLI：輸入 `/remote-control`，會印出該 session 的直接連結。
- Gemini for Mac 內建的 Antigravity：找不到開關或連結，對話選單只能複製 conversation ID。改用獨立 App 接手同一個對話是否可行，未驗證。
