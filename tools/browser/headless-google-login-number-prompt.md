---
title: 無螢幕主機用 Google 登入 Notion：手機選數字逾時、彈窗卡住、登入後仍是登入牆、Cookie 匯入無效
scope: tools/browser
status: active
updated: 2026-12-28
tags: [google, 2fa, headless, playwright, cdp, notion, oauth, cookie]
---

# 無螢幕主機用 Google 登入 Notion

- 手機要選的數字：腳本讀到就寫進狀態檔並繼續等，agent 立刻轉告使用者。跑完才回報會逾時，重跑又換一個數字。瀏覽器 profile 放持久目錄，放 `/tmp` 登入會不見。
- 每次重試前先關掉殘留的舊彈窗。選帳戶頁和同意頁要分開判斷，按鈕文字會跟著介面語言變；曾在選帳戶頁就按了「繼續」而卡住。
- 有登入也只能讀該帳號獲得分享的頁面。先用使用者自己的瀏覽器開同一頁；那裡也是登入牆，就不必再查 Cookie。
- 從 `app.notion.com` 匯出 Cookie 再用 `context.add_cookies()` 注入後，曾有 `notion.so` 仍是未登入的情況，以能讀到目標頁為準。Cookie 不要請人貼進對話，用完就刪；進了紀錄就要登出所有裝置。
