---
title: Antigravity 內建瀏覽器檔案上傳即使在 Turbo 模式仍強制單次確認
scope: tools/antigravity
tool: Antigravity App built-in browser subagent
status: active
confidence: high
evidence: >-
  2026-12-04 查核官方文件 https://antigravity.google/docs/browser#permissions-and-safety-guardrails
  與 https://antigravity.google/docs/permissions，並於 NTU COOL 多檔上傳實測確認。
created: 2026-12-05
updated: 2026-12-05
tags:
  - antigravity
  - browser
  - turbo
  - permissions
  - file-upload
---

# Antigravity 內建瀏覽器檔案上傳與 Turbo 權限邊界

## 觸發情境

使用 Antigravity App 內建 `browser` subagent 上傳檔案時，即使已開啟 **Turbo** 預設或在網域白名單放行該網站，仍逐檔跳出 `Allow uploading <files> to <origin>?` 確認視窗。

## 驗證結論與對應做法

- **檔案上傳強制單次確認，無法關閉**：官方安全護欄規定，每次檔案上傳都必須點擊 `Yes, allow this time`，沒有 `Always allow`，即使在 **Turbo** 模式或將網域加入白名單也一樣。
- **Turbo 模式實際放行與仍攔截項目**：
  - 自動放行：一般網站導覽與互動（`execute_url`）、一般 HTTP(S) 下載（`download_url`），但 Deny 清單優先（`Deny > Ask > Allow`）。
  - 仍強制詢問或封鎖：檔案上傳、`data:`/`blob:` 下載、登入頁、付款頁，以及可執行檔／腳本／主動標記檔下載（`.exe`, `.dmg`, `.sh`, `.html`, `.svg` 等）。
- **網域白名單設定位置**：在 **Settings → General → Global Permissions**（或 **Browser Actuation Rules**）新增 `execute_url(<domain>)` 與 `download_url(<domain>)` 到 Allow，可免除導覽與一般下載詢問，但不影響上傳確認。
- **多檔表單減少確認次數**：像 NTU COOL（Canvas）這類每點一次「新增檔案」就多出一個單檔 `<input type="file">` 的網站，傳 $N$ 個檔會觸發 $N$ 次上傳確認。若作業允許打包提交，先壓成單一 `.zip` 再上傳即可縮成 1 次；支援 `<input multiple>` 的網站則一次選齊可只確認 1 次。
