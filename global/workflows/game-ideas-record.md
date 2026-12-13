---
title: 遊戲點子紀錄查詢與新增位置（Google Docs 點子紀錄）
scope: global
status: active
updated: 2026-12-13
tags:
  - game-ideas
  - google-docs
  - gws
---

## 觸發時機

當使用者要求查看、整理、回顧或新增「遊戲點子」、「game ideas」、「點子紀錄」時，使用 `gws` CLI 直接讀取或更新雲端文件，不要只依賴本機快取。

## 權威位置與隱私邊界

- **主要文件**：Google Docs `點子紀錄`（位於 Google Drive `vital docs` 資料夾內）的 **`新點子`** 分頁。
- **歷史參考位置**：Google Drive `Obsidian/Ideas` 資料夾內存有較早期的獨立 `.md` 點子草稿。
- 本 repository 為公開庫，**禁止**將私人的遊戲點子內容、Google Docs/Drive file ID 或連結寫入本筆記；每次需要時透過 `gws` 動態查詢。

## `gws` 查詢、讀取與新增方式

`點子紀錄` 為多分頁（multi-tab）Google Docs；若省略 `includeTabsContent: true` 或寫入時省略 `tabId`，會漏讀分頁或寫入錯誤分頁。

```bash
# 1. 依檔名查詢 documentId
gws drive files list --params '{"q": "name = '\''點子紀錄'\'' and mimeType = '\''application/vnd.google-apps.document'\'' and trashed = false", "fields": "files(id, name, parents)"}'

# 2. 讀取所有分頁內容與目標 tabId（找到「新點子」分頁）
gws docs documents get --params '{"documentId": "<DOC_ID>", "includeTabsContent": true}'

# 3. 附加新點子到「新點子」分頁結尾
gws docs documents batchUpdate \
  --params '{"documentId": "<DOC_ID>"}' \
  --json '{"requests": [{"insertText": {"endOfSegmentLocation": {"tabId": "<NEW_IDEAS_TAB_ID>"}, "text": "\n\n<NEW_IDEA_TEXT>"}}]}'
```

寫入後再用 `gws docs documents get`（含 `includeTabsContent: true`）回讀確認新點子已落在 `新點子` 分頁尾端。
