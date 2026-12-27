---
title: "需要登入的網頁表單：控制工具逾時、附件 picker 與 Google 表單的陷阱"
scope: global/workflows
status: active
updated: 2026-12-28
---

# 需要登入的網頁表單

- 要接管使用者的瀏覽器須先取得同意；先看有沒有官方 API 或已連線的 connector。CAPTCHA、OTP 交給使用者，完成後接著做。
- **控制工具逾時，頁面可能仍在執行。** `Emulation.setFocusEmulationEnabled` timeout 與 `noWindowsAvailable` 曾只影響其中一種控制工具。先核對 URL、可見結果和載入狀態，再決定是否換工具，避免重複提交。
- Sparkle 留下的更新副本會讓 bundle ID 變模糊，可改用主 App 的完整路徑。
- **在 Drive 搜尋 Google 表單只出現回覆試算表。** 到 Google Forms 首頁找原始表單。
- **改 Google 表單選項後，歷史回覆仍可能是舊字串，** 不要去改它；統計時分清提交時間和事件日期。編輯後等雲端保存，重新載入檢查題名、選項及「其他」。
- **Google Photos 剛上傳的圖搜不到中文關鍵字。** 用影像上的英文或「最近新增」定位，單張按 `Shift+D` 下載，再核對檔案格式。
- **Google Forms 的檔案 picker 不能用頁面 JS 塞本機檔案**（對 loopback 的 fetch 回 `Failed to fetch`）。可把檔案放進 Google Drive for desktop 的同步目錄，再從 picker 的「我的雲端硬碟」選取。送出後確認檔案已複製到表單，再清理備用檔。
- 內嵌瀏覽器的 `window.open` 可能取代原分頁；草稿恢復後重查單選與附件。
