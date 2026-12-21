---
title: SwairM5 DVLab IKEv2 VPN 原生捷徑與命令列控制
scope: machines/swairM5
status: active
created: 2026-10-05
updated: 2026-12-22
tags: [DVLab, VPN, IKEv2, Apple-Shortcuts, shortcuts, macOS]
---

# DVLab VPN：連線與斷線

搜尋關鍵字：DVLab VPN、DVLab IKEv2、Apple Shortcuts、Apple 捷徑、VPN 連線 斷線、shortcuts run、scutil No service、vpnutil。

SwairM5 用 Apple「捷徑」控制 VPN，兩個捷徑都選取既有 VPN `DVLab IKEv2`：

```sh
shortcuts run "DVLab 連線"
shortcuts run "DVLab 斷線"
```

- 兩個捷徑只用原生 Set VPN 動作（`is.workflow.actions.vpn.set`），分別為 Connect 與 Disconnect；沒有 shell 動作或第三方工具依賴。
- macOS 命令列執行可能自動追加原生輸出動作，不能只依動作數量判斷捷徑內容。
- Homebrew `timac/vpnstatus/vpnutil` 已從 SwairM5 移除。不需要重新安裝 vpnutil、另建 VPN profile 或寫 UI automation。

## 使用與驗證

1. 先用 QMD `memory` collection 搜尋 `DVLab VPN` 或 `DVLab IKEv2` 讀取此文件，再以 `shortcuts list` 確認兩個名稱仍存在。
2. 使用者要求連線或斷線時，執行對應指令。捷徑完成不代表 VPN 已完成握手。輪詢 `scutil --nwi`，等對應 VPN 的 `ipsec` 介面及 VPN server 資訊出現（連線）或消失（斷線）。多條 VPN 並存時，須核對系統設定中目標 VPN 的狀態。
3. 需要實驗室資源時，以該資源的路由及實際可達性驗證。不要僅憑 exit code 或 VPN 開關宣稱可用。測試後恢復使用者原本的連線狀態。
4. 捷徑需要登入中的 macOS 使用者工作階段。畫面鎖定、互動授權或登入提示阻擋時，讓使用者處理，不讀取或儲存憑證。不要推論無人登入時也能操作。

## scutil 為什麼看不到這個 VPN

- 本機既有 profile 儲存在 NetworkExtension 設定，protocol 為 `NEVPNProtocolIKEv2`。
- `scutil --nc list` 走 SystemConfiguration 的 current network set，不是所有 NetworkExtension 設定的總表。
- 因此名稱或 UUID 查詢回報 `No service` 時，不代表 VPN 不存在。
- 診斷時只讀設定的名稱、protocol 等必要欄位，不匯出原始 VPN plist 或鑰匙圈資料。

控制中心開關的做法見 [dvlab-vpn-control-center-toggle.md](dvlab-vpn-control-center-toggle.md)。

## 相關紀錄與來源

- [DVLab VPN 列印驗證](kyocera-ecosys-m6635cidn-ipp-print.md)：保留印表機 route／job completion 的獨立驗證。
- [Apple：從命令列執行捷徑](https://support.apple.com/guide/shortcuts-mac/run-shortcuts-from-the-command-line-apd455c82f02/mac)
- [Apple configd：SCNetworkConnectionCopyAvailableServices](https://github.com/apple-oss-distributions/configd/blob/main/SystemConfiguration.fproj/SCNetworkConnection.c)
