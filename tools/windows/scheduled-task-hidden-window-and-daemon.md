---
title: Windows 排程工作：IgnoreNew 擋不住已脫離的程式、工作隨 SSH 結束以 0xc000013a 停止、從 SSH 操作桌面
scope: tools/windows
status: active
updated: 2026-12-28
tags: [windows, schtasks, powershell, ssh]
---

- **重複啟動 daemon。** 程式脫離工作後，工作狀態是 Ready，所以 `IgnoreNew` 擋不住下一次觸發；`schtasks /End` 也不會結束它，舊程式繼續服務，看起來像新設定沒生效。程式自己要能偵測「已在執行」並正常退出。
- `AtLogOn` 的互動工作由 SSH 啟動時，曾隨 SSH 結束而以 `0xc000013a` 停止。純背景服務可用 SYSTEM 加 `AtStartup`。
- 需要使用者的桌面、憑證或工具時留在 `InteractiveToken`，代價是必須先登入。改成服務帳戶可能遇到登入錯誤 1069／1326。
- 查閃窗時，看到隱藏的 conhost 不代表有閃窗，要用程序監看確認建立順序。

## 從 SSH 擷取或操作桌面

SSH 在非互動 session，`MainWindowTitle` 可能是空的，`CopyFromScreen` 可能得到黑圖。取得使用者同意後：

1. `Get-Process explorer -IncludeUserName` 找出目前登入的使用者。
2. 用一次性工作 `schtasks /create … /it /ru <使用者>` 在他的桌面執行腳本。
3. 檢查工作結果與實際圖片，再刪除工作。

私人細節：用 `qmd.sh --private` 搜尋「Windows 排程 runner」
