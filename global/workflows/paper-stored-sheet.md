---
title: Paper Stored 論文試算表欄位規範與批次更新流程（gws）
scope: global
status: active
updated: 2026-12-13
tags:
  - paper-stored
  - google-sheets
  - gws
  - research-workflow
---

## 觸發時機

當使用者要求檢視、整理、補充或批次更新論文清單試算表 `Paper Stored`（特別是三個核心分頁：`LLM 驗證`、`LLM Solver`、`LLM 生成`）時，直接透過 `gws` CLI 動態查詢並讀寫雲端試算表，不依賴過期的本機匯出檔。

## 權威位置與隱私邊界

- 試算表名稱：`Paper Stored`。
- 本 repository 為公開庫，**禁止**將 Google Sheet ID、試算表網址、信箱或個人本機路徑寫入本筆記；每次使用時皆透過 `gws drive files list` 依檔名動態查詢 `<SPREADSHEET_ID>`。

## 核心分頁欄位與格式紅線

三個核心分頁（`LLM 驗證`、`LLM Solver`、`LLM 生成`）固定採用 7 欄結構，更新時保留既有的 `A:D` 欄與其他分頁不動：

`Paper | Link | Tags | Alternate link | Notes | Role | Takeaway / Limit`

1. **不設閱讀／拍板狀態欄**：不要加入「未讀／讀到一半」等狀態欄；放上試算表的論文預設皆屬已讀範圍。
2. **單行極簡字數**：
   - `Notes`（`E` 欄，寬 `180px`）與 `Takeaway / Limit`（`G` 欄，寬 `220px`）皆須壓在**單行約 8–12 字內**，不寫長段摘要，垂直置中並啟用 `WRAP`。
   - `Takeaway / Limit` 採 **`借<3-5字>｜<3-5字具體弱點>`** 格式，右側弱點必須對應論文實際實驗結果或 Limitations。
3. **`Role`（`F` 欄，寬 `140px`）**：使用非嚴格下拉選單（`strict: false`），8 個標準定位為：
   `直接對手`、`架構樣板`、`上層策略`、`中層Checker`、`下層Solver`、`對照組`、`題庫來源`、`延伸參考`。
4. **批次補齊成本與誠實邊界**：
   - 批次閱讀多篇論文補表時，先確保取得全文純文字（優先重用既有全文快取，缺檔再下載開放 PDF 解析），再用較便宜模型（如 `flash`）分批精讀全文提取欄位，避免依賴摘要硬猜。
   - 遇到付費牆或無法取得公開全文的論文（如部分會議論文），須如實標註（例如 `借靜態分析｜付費缺全文`），不可編造弱點細節。

## `gws` 查詢、更新與驗證命令

```bash
# 1. 依檔名動態查詢試算表 ID
gws drive files list --params '{"q": "name = '\''Paper Stored'\'' and mimeType = '\''application/vnd.google-apps.spreadsheet'\'' and trashed = false", "fields": "files(id, name, modifiedTime)"}'

# 2. 讀取既有範圍確認列號與樣式
gws sheets spreadsheets values batchGet --params '{"spreadsheetId": "<SPREADSHEET_ID>", "ranges": ["'\''LLM 驗證'\''!A1:G50", "'\''LLM Solver'\''!A1:G50", "'\''LLM 生成'\''!A1:G50"]}'

# 3. 批次寫入 E:G 欄（保持 A:D 與其他分頁不動）
gws sheets spreadsheets values batchUpdate --params '{"spreadsheetId": "<SPREADSHEET_ID>"}' --json '<BATCH_UPDATE_JSON>'
```

寫入後須再執行 `gws sheets spreadsheets values batchGet` 回讀確認：補齊空欄後的 `A:D` 與更新前完全一致、所有目標列的 `Notes` 與 `Takeaway / Limit` 皆為單行短句且無換行，且 `Role` 皆落在標準分類清單內。
