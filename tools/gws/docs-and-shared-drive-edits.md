---
title: 用 API 改 Google Docs：確認登入的是哪個帳號、附加到指定分頁結尾、Markdown 轉入
scope: tools/gws
status: active
updated: 2026-12-28
tags: [gws, google-docs, google-drive, tabs]
---

# 用 API 改 Google Docs

- 寫之前用 Drive `about.user` 確認目前工具登入的是哪個帳號；顯示名稱或 URL 的 `u/N` 不能證明身分。
- 改既有文件時依 file ID 增量修改，帶 `writeControl.requiredRevisionId`；避免整份覆蓋或同名副本。
- 多分頁文件：讀取省略 `includeTabsContent: true` 會漏讀分頁，寫入省略 `tabId` 會寫錯分頁。
- 附加到指定分頁結尾不必算 index：`insertText` 用 `"endOfSegmentLocation": {"tabId": "<TAB_ID>"}`。
- 寫後匯出 `text/plain` 比對時，先正規化 CRLF。
- Markdown 轉入：Pandoc rich HTML 拿掉 `<title>` 後貼入，匯出 DOCX 檢查標題、表格、等寬程式碼。

私人細節：私人庫 `global/workflows/game-ideas-record.md`
