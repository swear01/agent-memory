---
title: swop DeepSeek Gateway 排程、DPAPI 金鑰與換檔
scope: machines/swop
machine: swop
status: active
created: 2026-09-04
updated: 2026-12-22
tags:
  - windows
  - deepseek
  - gateway
  - scheduled-task
  - dpapi
  - powershell
---

# DeepSeek Gateway（SWOP）

- `DeepSeek Gateway (SWOP)` 以 SYSTEM / AtStartup 執行，監聽同機 `127.0.0.1:35001/v1`。AtLogOn interactive task 曾隨 SSH 以 0xc000013a 結束。
- Gateway、launcher 與 ACL 保護的 LocalMachine DPAPI 檔位於 `<program-data>/DeepSeekGateway`。解密值只進 launcher Process 層。
- 正式 exe 與 user-local exe 都要核對。
- 換檔步驟：先 drain 連線並停原 task，只收核實 executable path 的 child，原子換檔後再啟原 task。
- PowerShell `[IO.File]::Replace` 的第三參數要用明確的備份路徑；`$null` 會轉成空字串，報 illegal path。
- 換檔失敗時，恢復原檔與原 task，不能用臨時 user process 冒充。
- 看到 200 時另核對 response upstream。路由背景見 [fleet routing](../../projects/deepseek-latch-gateway/cliproxyapi-retirement.md)。

## PowerShell 5.1 native stderr

- PowerShell 5.1 的 native stderr redirect 搭配 `$ErrorActionPreference = 'Stop'`，會把 provider 訊息當成 NativeCommandError，Gateway 可在第一次失敗輸出時就退出。
- DPAPI／secret 前置驗證保留 Stop。只有 native invocation 改成 Continue，並保留 `exit $LASTEXITCODE`。
- 驗證要送實際請求後，查同一 listener PID。startup health 成功不足以證明。
