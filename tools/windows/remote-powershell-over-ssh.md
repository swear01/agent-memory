---
title: 經 SSH 跑 PowerShell：irm 回 Access is denied、node -e 內容被改、5.1 的怪錯誤、檔案權限一律 0666
scope: tools/windows
status: active
updated: 2026-12-28
tags: [windows, powershell, ssh]
---

## 傳送與輸出

- `irm <url> | iex` 在 SSH 裡回 `Access is denied` 時，改成 `Invoke-WebRequest -OutFile` 下載、檢查後再 `-File` 執行。
- 輸出變成 CLIXML 或一片空白，不代表命令沒執行。把不含敏感資料的結果寫進暫存檔再讀回。

## PowerShell 5.1 的陷阱

- `[IO.File]::Replace` 第三個參數傳 `$null` 會變成空字串而報 illegal path，要給明確的備份路徑。
- 函式不要取名 `H`，那是 `Get-History` 的別名。
- 不要用 `node -e "..."` 跑稍長的 JS：`${x}` 先被展開成空字串，反引號是跳脫字元，內層引號會掉，錯誤（`Expression expected`、`console.log((, ):`）看起來像 JS 寫錯。寫成 `.mjs` 檔再執行。
- `[Convert]::FromBase64String($text -replace '\s','')` 報找不到 2 個參數的多載：方法呼叫裡的逗號先被當成參數分隔，運算式要再包一層括號。
- 連上 VPN 後，同一個 PowerShell 程序的 HTTP 逾時，但其他工具正常：用新的 PowerShell 程序重跑（原因未驗證）。

## 其他

- Windows 的 Python `stat` 一律回報檔案權限 0666，所以要求設定檔為 `0600` 的 Unix 工具會拒絕執行，`chmod` 也沒用。可以改在 Linux 主機上執行該工具。
- SSH 裡讀不到 junction 指向的內容，不代表桌面使用者的程式也讀不到，要用實際執行該程式的身分核對；反過來也一樣。
- 擷取桌面要在互動 session 執行，見 [排程工作](scheduled-task-hidden-window-and-daemon.md)。

私人細節：用 `qmd.sh --private` 搜尋「Windows SSH 連線路徑」
