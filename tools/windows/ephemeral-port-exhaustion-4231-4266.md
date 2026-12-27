---
title: Windows 事件 Tcpip 4231／4266：臨時連接埠配置失敗的查法
scope: tools/windows
status: active
updated: 2026-12-28
tags: [windows, tcpip, ephemeral-port, afd, etw, handle]
---

# Tcpip 4231／4266：臨時連接埠配置失敗

事件 XML 的 Execution PID 4 是記錄者，不是元凶。AFD 句柄、總句柄、已綁定的 port 是三種不同的數字，分開記。TCP TIME_WAIT 不能解釋 UDP 失敗（4266）。事後的快照通常看不到耗盡，所以要用事件觸發擷取。

## 數 AFD 句柄

- 用 Sysinternals `handle.exe -accepteula -nobanner -a -v Afd`，只計 `Type=File` 且 Name 以 `\Device\Afd` 開頭的列；CSV 的欄名和文字要先 trim。
- 列數等於總句柄數時，內容仍可能全是 Unknown，要另外確認分類。
- 一般權限和提升權限的結果不能直接相減，那不是新增或釋放。
- 從 Microsoft Store 安裝時，用 `AppxPackage` 的 `InstallLocation` 找路徑；更新後版本目錄會變。

## 用 ETW 找呼叫者

- 用 `logman` 開 Winsock-AFD provider，設循環緩衝（例如 256 MB），事件觸發時才停下保存。它不含封包內容，但有 PID 和位址。
- Bind 事件 1029 的 `0xC0000209`（STATUS_TOO_MANY_ADDRESSES）才是配置失敗；`0xC0000043` 是重複綁定。
- Payload 裡的 Process 是指標，可能被重用。要靠時間、HeaderPID、endpoint 和事件 1000 的 ProcessId 對回行程。
- 失敗的呼叫者不等於用掉資源的人。建立和關閉的次數只是嘗試，不能相減當成存活數。
- session 不會跨重開機，確認 ETL 檔案的實際時間和內容。

## 其他

- 分辨開機類型：Kernel-Boot 27 的 BootType 0 是完整開機，1 是 Fast Startup，後者不會重建核心狀態。

相關：[Discord 通話時句柄增加](discord-audio-handle-growth.md)

私人細節：用 `qmd.sh --private` 搜尋「連接埠 port-monitor」
