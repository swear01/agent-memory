---
title: 雙擊就能用的單檔 HTML 答案卷：存回原檔，以及「看似已存、壓縮檔卻是空白卷」
scope: tools/browser
status: active
updated: 2026-12-28
tags: [html, file-url, localStorage, showSaveFilePicker, form]
---

# 單檔 HTML 答案卷

- Chrome／Edge 的 `showSaveFilePicker` 在 `file://` 下也有：第一次按 Save 選同一個檔案，之後自動改寫它，不必下載新檔。存檔對話框只用替身測過。Safari／Firefox 改為下載新檔，提示使用者取代舊檔（實際操作未驗證）。
- **自動保存不等於已寫進檔案。** 沒按過 Save 的人在同一個瀏覽器重開，localStorage 會補回答案，看起來已存好，壓縮檔裡卻是空白卷。還原時要明說「尚未寫入檔案」。
- 同資料夾的截圖用固定檔名載入，可標示 Found／Missing。
- 用程式改寫輸入框的內容會清掉瀏覽器的復原紀錄。
- 個人的深淺色選擇不要寫進存出的檔案。
