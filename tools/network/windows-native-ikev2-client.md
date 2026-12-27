---
title: "Windows 原生 IKEv2 用戶端排查"
scope: tools/network
status: active
updated: 2026-12-28
tags: [windows, ikev2, vpn, 809, 828, psk, eap]
---

# Windows 原生 IKEv2 用戶端排查

## 一直回 809／828 連不上

- **伺服器只給 PSK 就不可能連上。** Windows 原生 IKEv2 只支援憑證或 EAP；同一組設定在 Mac 可用不代表 Windows 可用。閘道端會記 `Authentication method mismatch`，Remote ID 為 null。`Set-VpnConnection -L2tpPsk` 會把 TunnelType 改成 L2TP，在 `rasphone.pbk` 硬寫 PSK 也沒用。改用伺服器憑證加 EAP-MSCHAPv2 後連上。
- **RasClient 先記 `link established`，不代表封包到了閘道。** 目標 IP 不是防火牆實際持有的位址，或目標 IP 已整個 DNAT 給內部主機時，也是同樣的事件。先在閘道確認收到來源 IP 的 UDP 500／4500，再查認證。解法是給 VPN 一個沒有被 DNAT 的獨立位址，憑證 SAN 與用戶端 profile 一起改。
- **請對方查防火牆紀錄卻查不到。** 紀錄是環狀緩衝，半小時內就被覆蓋，沒開 debug 也沒有可判讀的錯誤。先請對方開好 IKE／IPsec debug，再撥號一次，立刻回報到秒的時間、來源公網 IP 和目標 IP。
- **安裝腳本跑完卻找不到 phonebook 項目。** PowerShell 5.1 的 `Set-Content -Encoding UTF8` 會寫入 BOM；`rasphone.pbk` 要用 `UTF8Encoding($false)` 寫。

## 連上後約五分鐘斷線（RasClient 20226／828）

用 `Get-NetIPsecQuickModeSA` 看實際 `IdleDurationSeconds`。曾把全域與 RRAS 值設 3600，SA 仍是 300；Windows 11 Home 的 `netsh ras set ikev2connection idletimeout=60` 回參數錯誤。尚無已驗證的修法。
