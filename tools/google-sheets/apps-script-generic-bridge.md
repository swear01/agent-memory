---
title: 不建 GCP 專案，讓 agent 用 Apps Script 讀寫 Google 試算表
scope: tools/google-sheets
status: active
updated: 2026-12-28
tags: [google-sheets, apps-script, oauth, web-app, tables]
---

# 用 Apps Script 讓 agent 讀寫 Google 試算表

適用：個人 Google 帳號的試算表要讓 agent 長期讀寫，而使用者不想開 Google Cloud 專案。已有 `gws` 或自己的 OAuth 用戶端時，直接用那個比較簡單。

## 走不通的路

- `gcloud auth application-default login --scopes=…/spreadsheets,…/cloud-platform`：畫面寫「系統已封鎖這個應用程式」。
- 在 Apps Script 裡用 `UrlFetchApp` 轉發到 `sheets.googleapis.com`：一直回報缺 `script.external_request`。更新部署、在編輯器執行 `doPost`、在 `appsscript.json` 寫 `oauthScopes` 都沒有解決，原因沒查出來。

## 可行的做法

1. 試算表 → 擴充功能 → Apps Script。左側「服務」加入 **Google Sheets API**（進階服務），不需要 `UrlFetchApp`。
2. 第一版就寫成通用入口，以後才不用一直請使用者貼新程式：
   - 改：`Sheets.Spreadsheets.batchUpdate({requests}, id)`，requests 由呼叫端傳入。
   - 讀寫值：`Sheets.Spreadsheets.Values.get／update／append`。
   - **讀結構：** `Sheets.Spreadsheets.get`。漏掉它就拿不到 `tableId` 和表格範圍，改不了既有表格。
3. 部署成「**網頁應用程式**」，執行身分「我」、存取「任何人」。知道網址就能呼叫，所以程式裡要驗一個隨機長字串；它等同密碼，不要寫進文件或 repo。
4. 只加服務、沒在同一個部署發佈新版本時，仍會報 `Sheets is not defined`。

從試算表開 Apps Script 出現「很抱歉，目前無法開啟這個檔案」：用只登入該帳號的無痕視窗，或改從 script.google.com 建立（未驗證是哪一招有效）。

## 表格與下拉選單

- 使用者說「轉換為表格」是指 Tables 功能（`addTable`，欄位型別設成下拉），不是每格各設資料驗證。
- 用 API 附加的列不保證會納入表格。寫入或刪列後用 `updateTable` 把 `range` 調到資料列數。
- 下拉欄的既有值必須完全等於清單項目，否則會標成無效。
