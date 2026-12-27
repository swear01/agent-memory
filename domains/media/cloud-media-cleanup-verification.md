---
title: "清理雲端相片原件與影片轉存 YouTube：重複項誤判、Shorts 漏查與 Drive 刪檔權限錯誤"
scope: domains/media
status: active
updated: 2026-12-28
---

# 清理雲端相片原件與影片轉存 YouTube

## 刪原件前
- Google Photos Takeout 的相簿重複匯出、supplemental JSON、同檔名異內容、同內容異雲端身分，都不能直接當 duplicate。
- 先確認替代品仍在主庫；只移到垃圾桶，不清空。
- 免計配額取決於上傳政策，不能由拍攝年份推定。

私人細節：用 `qmd.sh --private` 搜尋「Google Drive 清理」。

## 影片轉存 YouTube

- **一次選檔上限不是每日配額。** Studio 當時一次可選 15 支，頻道另有動態的 24 小時配額，私人影片、網頁和 API 都受限。碰到上限就保存批次狀態；還能上傳時不必等到隔天。
- **重複上傳成草稿。** 直式且不超過 3 分鐘的來源會進 Shorts，只查影片列表會漏掉。上傳前同時核對影片、Shorts 與草稿。
- **macOS `trash` 對 Drive File Provider 的檔案回權限錯誤。** 改用 Drive trash API 或 Finder，不要改用 `rm`。

私人細節：用 `qmd.sh --private` 搜尋「影片 YouTube 偏好」。
