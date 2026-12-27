---
title: 用程式查臺大歷年課程、論文作者中文名與電機系教室借用
scope: domains/ntu
status: active
updated: 2026-12-28
tags: [ntu, course, nol, catalog, thesis]
---

2026-08 實測。

## 舊課程網 `nol.ntu.edu.tw`

- `search_result.php` 可以用 GET 查。學期參數是 `current_sem`（例如 `114-2`），不是 `semester`。參數錯了不報錯，只回 0 筆或目前學期，很容易誤判成「沒開課」。
- 要帶完整的表單參數。`cstype` 決定用什麼查（教師、識別碼等），對照頁面表單的 JS 最快。
- `print_table.php` 要正確的 `ser_no`，它每學期都變，沒有就回空表。先用搜尋取得流水號，再組課程大綱連結。
- 聯合授課的教師欄可能只列主授者。用教師名查不到時，改用課名或課號查，再看備註欄。

## 新課程網 `course.ntu.edu.tw`

- 搜尋頁 `/search/quick?k=<課名>` 公開，但只查目前學期，網址加 `semester`、`sem`、`term` 都無效。
- `POST /api/v1/courses/search/quick`，body 的 `query.semester` 可指定舊學期，不用登入。
- 未登入時 `/courses/<id>` 轉到 SSO。有沒有可公開分享的課程深層連結：未驗證。

## 由英文名找中文名

- 查臺大論文典藏（TDR）的作者資料和論文頁，並用指導教授確認是同一人。
- 不要用拼音猜字，實際查過多次猜錯。社群網站的同名者也可能是別組的人。

## 電機系教室借用

「教室課表查詢系統」主要顯示固定課程，整週空白不代表沒人借。要看「教室、會議室、研討室借用查詢系統」（`eeoffice/classroom/classroom2.php`，2026-09-15 可用）：電機學群學生專區 → 空間專區，選建物、房間與日期。多間要逐間查。
