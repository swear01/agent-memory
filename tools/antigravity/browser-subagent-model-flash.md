---
title: Antigravity 內建 browser subagent：Model flash、登入分頁與檔案上傳權限
scope: tools/antigravity
tool: Antigravity App built-in browser subagent
status: active
confidence: high
created: 2026-12-05
updated: 2026-12-28
tags: [antigravity, browser, subagent, webview-browser, chrome-connection-failed, flash, turbo, permissions, file-upload]
---

## 呼叫時須傳 `Model: "flash"`

症狀：`invoke_subagent(TypeName="browser")` 報 `CHROME_CONNECTION_FAILED`（找不到 Chrome 的 `DevToolsActivePort`），內建瀏覽器分頁沒有打開。

原因（macOS App v2.41.1 實測，新版重驗）：`Model: "flash"` 時用內建的 `webview_browser`；省略 `Model`（`inherit`，主模型非 flash）時會載入 `mcp_chrome_devtools_*`，去連外接 Chrome。

- 一律明確傳 `Model: "flash"`，除非使用者指定別的模型。prompt 不要寫「in Chrome」。
- 遇登入頁時，請使用者在內建瀏覽器分頁登入，再用 `send_message` 續用同一個 subagent `conversationId`，不要開新的。
- 只是要開頁面給人看時，寫明「開啟並捲到某段後立即結束」。subagent 還在執行時會佔著控制權，使用者無法捲動。

`tool list_pages is not enabled for server chrome_devtools`：開新對話沒有用。看得到工具 schema 不代表 server 已啟用，先查 `mcp_config.json` 是否列了該 server，以及外掛目錄有沒有 `.mcp.json`。補上 server 並重啟是否有效，未驗證。

## 登入、分頁與預覽

- **內建瀏覽器的登入和外部瀏覽器分開。** 在別的瀏覽器已登入，也要在內建分頁再登入一次。沙箱不支援 `page.context().cookies()`，網路紀錄裡的 `Cookie`／`Set-Cookie` 也會被清除，需要登入的操作就在該分頁內完成。
- **一邊上傳、一邊開預覽會互相干擾。** 另一個分頁收尾時，曾清掉上傳頁已選好、等待送出的檔案。核對完繳交回執再開或關其他分頁。
- **右側頁面空白、`net::ERR_EMPTY_RESPONSE`**：本機伺服器可能已卡住，`Address already in use` 只表示有行程在聽。換埠可恢復。

## 檔案上傳與 Turbo 權限

依[官方護欄](https://antigravity.google/docs/browser#permissions-and-safety-guardrails)與多檔上傳實測：

- **每次上傳都會跳出 `Allow uploading <files> to <origin>?`，無法關閉。** 必須點 `Yes, allow this time`，開 **Turbo** 或把網域加入白名單也一樣。
- Turbo 自動放行一般導覽與互動（`execute_url`）和一般下載（`download_url`），順序是 `Deny > Ask > Allow`。仍會詢問或封鎖：上傳、`data:`/`blob:` 下載、登入頁、付款頁，以及可執行檔、腳本、`.html`、`.svg` 等下載。
- 網域白名單在 **Settings → General → Global Permissions**（或 **Browser Actuation Rules**），加 `execute_url(<domain>)` 與 `download_url(<domain>)`。
- 減少確認次數：每個檔案各用一個 `<input type="file">` 的網站，傳 N 個檔就確認 N 次。允許打包時先壓成單一 `.zip`；支援 `<input multiple>` 時一次選齊。
