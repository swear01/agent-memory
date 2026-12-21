---
title: SwairM5 DVLab VPN 控制中心開關的架構與重建注意事項
scope: machines/swairM5
status: active
created: 2026-11-25
updated: 2026-12-22
tags: [DVLab, VPN, Control-Center, ControlWidget, launchd, LaunchAgent, shortcuts]
---

# DVLab VPN 控制中心開關

搜尋關鍵字：控制中心 VPN 開關、ControlWidgetToggle、DVLab VPN.app、LaunchAgent、notifyutil、VPNAppIntentWidgetExtension。

需要控制中心裡有能顯示連線狀態的 DVLab 開關。以下做法行不通：

- Shortcut 控制項只是按鈕，不顯示狀態。
- 系統內建的 `VPNAppIntentWidgetExtension` 不是控制中心控制項，搜不到。
- 開源 VPN Bar 靠 `scutil --nc list`，看不到 DVLab 的 profile（見 [dvlab-ikev2-shortcuts.md](dvlab-ikev2-shortcuts.md) 的 scutil 段落）。

## 目前的做法（不常駐記憶體）

- `/Applications/DVLab VPN.app` 是殼 app，含 WidgetKit `ControlWidgetToggle` 擴充。狀態在沙盒內用 `getifaddrs` 判斷：有 IPv4 位址的 `ipsec*` 介面即視為連線。
- 按下開關時，擴充執行 `notify_post("local.dvlab.vpn.connect"/".disconnect")`。
- `~/Library/LaunchAgents/local.dvlab.vpn.plist` 的 `LaunchEvents` 監聽 `com.apple.notifyd.matching`。收到上述通知或 `com.apple.system.config.network_change` 時，以 `--helper` 啟動 app 執行檔。helper 用 `xpc_set_event_stream_handler` 取走事件，執行兩個捷徑之一，呼叫 `ControlCenter.shared.reloadAllControls()`，約 10 秒後結束。監聽 network_change 讓從系統設定切換時，開關也會更新。
- 以個人開發團隊簽署（Xcode 已登入 Apple ID）。app 改自 VPN Bar（無授權條款，僅自用），已移除 Sparkle、App Group 與常駐背景 app。

## 依賴與重建

- `DVLab 連線`、`DVLab 斷線` 兩個捷徑是開關的依賴，不可刪除或改名。
- 重新建置後，須以 `launchctl bootout`／`bootstrap gui/<uid>` 重新載入 LaunchAgent。

## 驗證

- 以 `notifyutil -p local.dvlab.vpn.connect`／`.disconnect` 觸發，確認 `ipsec0` 出現／消失，helper 結束碼為 0 且沒有殘留程序。
- 也從系統設定切換 VPN，確認控制中心狀態會跟著變。
