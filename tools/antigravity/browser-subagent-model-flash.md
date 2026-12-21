---
title: Antigravity 內建 browser subagent：Model flash 與檔案上傳權限
scope: tools/antigravity
tool: Antigravity App built-in browser subagent
status: active
confidence: high
evidence: >-
  macOS Antigravity App v2.41.1 實測：省略 Model（inherit）會切到 mcp_chrome_devtools_* 並報 CHROME_CONNECTION_FAILED；明確傳 Model: "flash" 則正常啟用內建 webview_browser 分頁。上傳權限依官方文件 https://antigravity.google/docs/browser#permissions-and-safety-guardrails 與 https://antigravity.google/docs/permissions，並於 NTU COOL 多檔上傳實測確認。
created: 2026-12-05
updated: 2026-12-22
tags:
  - antigravity
  - browser
  - subagent
  - webview-browser
  - chrome-connection-failed
  - flash
  - turbo
  - permissions
  - file-upload
---

# Antigravity 內建 browser subagent：Model flash 與檔案上傳權限

## 呼叫時須傳 `Model: "flash"`

在 Antigravity App 中呼叫 `invoke_subagent(TypeName="browser")` 時，若省略 `Model`（預設 `inherit`，主模型為非 flash 模型）或在 prompt 中提及外接 Chrome，subagent 會報錯 `CHROME_CONNECTION_FAILED`（找不到 Chrome 的 `DevToolsActivePort`），未能打開 Antigravity 內建瀏覽器分頁。

- **根因（v2.41.1 實測）**：`browser` subagent 在 `Model: "flash"` 下使用內建 `webview_browser` 後端；改用 `inherit`（非 flash 模型）時會載入 `mcp_chrome_devtools_*` 工具並嘗試連外接 Google Chrome，因此在只裝 Brave 或未開 Chrome 遠端偵錯的機器上直接報 `CHROME_CONNECTION_FAILED`。
- **正確做法**：
  1. 呼叫 `invoke_subagent(TypeName="browser")` 時一律明確傳入 `Model: "flash"`（除非使用者明確指定其他模型）。
  2. Prompt 不要寫「in Chrome」等指向外接瀏覽器的字眼，直接描述要在內建瀏覽器開啟與互動的頁面與完成條件。
  3. 若遇登入頁，請使用者直接在 Antigravity 內建瀏覽器分頁登入，之後用 `send_message` 續用同一個 subagent `conversationId`，不要開新 subagent。
- 版本：此行為驗證於 macOS Antigravity App `v2.41.1`；若未來新版 Antigravity 讓所有模型都預設綁定 `webview_browser`，再重新驗證並更新本筆記。

## 檔案上傳與 Turbo 權限

上傳檔案時，即使已開啟 **Turbo** 或在網域白名單放行該網站，仍會逐檔跳出 `Allow uploading <files> to <origin>?` 確認視窗。

- **檔案上傳強制單次確認，無法關閉**：官方安全護欄規定，每次檔案上傳都必須點擊 `Yes, allow this time`，沒有 `Always allow`，即使在 **Turbo** 模式或將網域加入白名單也一樣。
- **Turbo 模式實際放行與仍攔截項目**：
  - 自動放行：一般網站導覽與互動（`execute_url`）、一般 HTTP(S) 下載（`download_url`），但 Deny 清單優先（`Deny > Ask > Allow`）。
  - 仍強制詢問或封鎖：檔案上傳、`data:`/`blob:` 下載、登入頁、付款頁，以及可執行檔／腳本／主動標記檔下載（`.exe`, `.dmg`, `.sh`, `.html`, `.svg` 等）。
- **網域白名單設定位置**：在 **Settings → General → Global Permissions**（或 **Browser Actuation Rules**）新增 `execute_url(<domain>)` 與 `download_url(<domain>)` 到 Allow，可免除導覽與一般下載詢問，但不影響上傳確認。
- **多檔表單減少確認次數**：像 NTU COOL（Canvas）這類每點一次「新增檔案」就多出一個單檔 `<input type="file">` 的網站，傳 $N$ 個檔會觸發 $N$ 次上傳確認。若作業允許打包提交，先壓成單一 `.zip` 再上傳即可縮成 1 次；支援 `<input multiple>` 的網站則一次選齊可只確認 1 次。
