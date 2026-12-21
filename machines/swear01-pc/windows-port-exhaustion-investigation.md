---
title: Swear01_PC Windows TCP UDP 臨時連接埠耗盡調查
scope: machine
machine: swear01-pc
status: active
updated: 2026-12-22
---

# Windows TCP／UDP 連接埠分配失敗與音訊句柄累積

症狀：事件 Tcpip 4231／4266 表示 TCP／UDP ephemeral port allocation failure。System XML 的 Execution PID 4 是記錄者。Discord 音訊句柄與死機檢查另見同目錄的 discord-audiodg-handle-growth.md 與 windows-freeze-chkdsk-powertoys.md。

## 先保住事件證據

- 失敗時立即交叉驗證：當下的 `Get-NetTCPConnection`（含 Bound、CloseWait、TimeWait）、`Get-NetUDPEndpoint`、PID＋StartTime、service、nonpaged pool、commit 和 AFD。
- AFD handles、總句柄、已綁定 port 數不可互換，要分開記錄。
- 核對 IPv4/IPv6 TCP/UDP 動態範圍和 excluded ports。歷史觀察皆為 49152–65535，只有 60 個預留，未發現大幅縮小。
- TCP TIME_WAIT 不能直接解釋 UDP。
- 完整 BootType 0 後和一般運行中都有失敗。Fast Startup 的 BootType 1 不等同重建核心。
- Kernel-Boot 27／Power 42、107／Power-Troubleshooter 1 等事件用來分類開機類型，不能一律歸因於休眠。

## 句柄計數方法

- 用 `handle.exe -accepteula -nobanner -a -v Afd` 取得 Sysinternals Handle 輸出。trim CSV 欄名與文字，只計 `Type=File`、Name 前綴為 `\Device\Afd` 的列。
- 比較音訊時，用相同 PID/StartTime 與 trim 後的 Type/Handle/Name。
- 列舉列數等於總句柄，仍可能全部是 Unknown，所以分類要另外驗證。
- 一般與提升權限的分類差不能當成新增或釋放。
- Store 更新後，用目前 `AppxPackage InstallLocation` 解出 `Tools\handle.exe`，不要釘住版本目錄。

## 監測與記錄

- `Port Resource Monitor` 每五分鐘從 Interactive/Highest 取樣，`Port Exhaustion Capture` 訂閱事件。
- 用 `wscript.exe //B //NoLogo` 的 hidden launcher 啟動，避免 PowerShell 視窗打斷使用者。
- 登出、睡眠、開機早期可能無資料。主排程 `LastTaskResult=0` 不代表 audio 子收集成功，要核對 `errors.jsonl`、CSV 檔大小和時間。
- 記錄保存在原工作區 `outputs/port-monitor`，原私人 log 不進共享 repo。

## ETW 追蹤

- 臨時 logman Winsock-AFD ETW 使用 256 MB circular buffer，事件觸發時才凍結。沒有封包內容，但含 PID／位址等中繼資料。
- 跟隨原七天期限，不擅自延長。
- Session 不跨重開，Interactive 任務無法保證覆蓋開機第一分鐘。
- trace 已停止時，凍結不可改 Captured 時間，要核對實體 ETL 的時間與事件。

## 故障指認

- Bind 1029 的 `0xC0000209`（STATUS_TOO_MANY_ADDRESSES）才是分配失敗；`0xC0000043` 的重複綁定對照不算。
- Payload Process 是 pointer，可能跨 socket 重用。要用實際時間、HeaderPID、相對 endpoint，建立事件 1000 的 ProcessId 與行程起始時間的比對。
- Brave network service 曾被證明是分配失敗的 caller，但 caller 不等於所有資源的消耗來源。
- 觀察到的建立／關閉呼叫只是嘗試次數，不能當成功生命周期淨額。
- WARP 手動斷線仍會記 network-change reconnect，許多事件只是重排 DNS／interface 列表。
- 更新 WARP 後 4231／4266 仍重現。
- 與 Wi-Fi／resume 的時間相關不足以建立根因。事件快照不支持持續數萬 sockets 或整機耗盡。歷史儲存驅動分配失敗也沒有直接因果證據。
- 在未獲授權前，保留現有 VPN 和監測。
