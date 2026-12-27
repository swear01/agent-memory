---
title: "macOS 的 IKEv2 VPN：用捷徑從命令列控制、控制中心狀態開關、連上但目標 timeout"
scope: tools/macos
status: active
updated: 2026-12-28
tags: [macOS, VPN, IKEv2, shortcuts, ControlWidgetToggle, WidgetKit, LaunchEvents, notifyutil]
---

# macOS 的 IKEv2 VPN：捷徑與控制中心開關

## 做法
捷徑用原生 Set VPN 動作（`is.workflow.actions.vpn.set`）選既有 VPN，再 `shortcuts run "<捷徑名>"`。

- 捷徑完成不代表握手完成。輪詢 `scutil --nwi` 看 `ipsec` 介面出現或消失；多 VPN 並存時核對目標那條。
- 需要登入中的 macOS 工作階段。

## `scutil --nc list` 看不到
NEVPN profile（`NEVPNProtocolIKEv2`）存在 NetworkExtension 設定，`scutil --nc` 只列 SystemConfiguration 的 network set，回 `No service` 不代表 VPN 不存在。

## VPN 已連線但目標 timeout
所在網路與遠端 LAN 網段相同時，macOS 把目標當本地裝置，封包不進 VPN，調整服務順序無效。
- 判斷：`route -n get <host>` 顯示 `en0`，但 `curl --interface ipsec0 http://<host>/` 成功。
- 處理：加只涵蓋目標主機的精確路由到 `ipsec` 介面，不含 gateway。不要把整段導入 VPN，gateway 位址相同時可能讓 VPN 斷線。VPN 重連後可能要再補。

## 匯入捷徑
- 「安全性設定不允許你執行工序指令動作」：由使用者在捷徑的進階設定勾選允許。
- 匯入同名只會新增一份；重名時用 `shortcuts list --show-identifiers` 取 UUID。
- 剛匯入可能顯示「0 個動作」，不代表是空的。macOS 命令列執行可能自動追加輸出動作。
## 控制中心裡會顯示狀態的開關

現成的做法不夠用：捷徑控制項只是按鈕，不顯示狀態；系統的 `VPNAppIntentWidgetExtension` 不是控制中心控制項，搜不到；靠 `scutil --nc list` 的開源工具看不到這種 profile（原因見上）。

不常駐記憶體的做法：

1. 殼 app 帶一個 WidgetKit `ControlWidgetToggle` 擴充。狀態在沙盒內用 `getifaddrs` 判斷：有 IPv4 位址的 `ipsec*` 介面就算連線。同時有其他 IPsec VPN 時可能誤判。
2. 按下開關時，擴充只做 `notify_post("<prefix>.connect")` 或 `.disconnect`。
3. LaunchAgent 的 `LaunchEvents` 監聽 `com.apple.notifyd.matching`，收到上述通知或 `com.apple.system.config.network_change` 就以 helper 模式啟動 app。helper 用 `xpc_set_event_stream_handler` 取走事件，執行連線或斷線的捷徑，呼叫 `ControlCenter.shared.reloadAllControls()`，約 10 秒後結束。監聽 network_change 讓從系統設定切換時開關也會更新。

- 開關依賴捷徑的名稱，捷徑不可刪除或改名。
- 重新建置後要 `launchctl bootout` 再 `bootstrap gui/<uid>`，見 [launchagent ad hoc binary deploy](launchagent-ad-hoc-binary-deploy.md)。
- 驗證：`notifyutil -p <prefix>.connect`／`.disconnect`，確認 `ipsec0` 出現或消失、helper 結束碼為 0、沒有殘留程序；再從系統設定切換 VPN，確認控制中心的狀態會跟著變。

私人細節：用 qmd.sh --private 搜尋「VPN 控制中心開關」
