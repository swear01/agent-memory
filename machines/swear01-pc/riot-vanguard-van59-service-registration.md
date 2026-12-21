---
title: SWear01_PC 的 Riot Vanguard VAN 59／VAN 57 服務註冊與開機載入失配
scope: machine
machine: SWear01_PC
status: active
created: 2026-09-04
updated: 2026-12-22
tags:
  - windows
  - riot-vanguard
  - league-of-legends
  - van-59
  - van-57
  - service-control-manager
---

# VAN 59／VAN 57 的服務註冊與開機載入失配

適用環境：Windows 11 build 26200、League of Legends 16.17、Riot Vanguard 1.19.0.6。

## 症狀與判讀

- League Client 出現 `VGC connect: Failed to connect to Vanguard client`、Vanguard status `-81`、exit code `59`（VAN 59）。
- `sc queryex vgc` 的 `WIN32_EXIT_CODE 1`（`ERROR_INVALID_FUNCTION`／`Incorrect function`）只是表層翻譯，具體的 `SERVICE_EXIT_CODE` 是 `59`。Event ID 7023 的 `Incorrect function` 不是獨立根因。
- 不要只根據 Event ID 7023 或手動啟動 `vgc` 的對話框判斷。同時查看 `sc queryex vgc` 的 service-specific exit code、`sc query vgk`、Pre-Check 狀態，以及 League Client 的 Vanguard connect 訊息。
- VAN 57：`vgc` 以 service-specific exit code `57` 結束，Riot Client 收到 `PLAYER_LACKS_VANGUARD_SESSION`，玩家會被移出列隊。
- `vgk` 不存在於 Service Control Manager、`Win32_SystemDriver` 或 `HKLM\SYSTEM\CurrentControlSet\Services`，但 `vgk.sys` 仍存在。`vgc` 為 `DEMAND_START`。
- 本機 Pre-Check 未啟用：VGTray settings 的 Pre-Check 欄位均為 `0`，Riot Client 的 `onDemandVanguard.enabled` 為 `false`。依 Riot 官方文件，未啟用 Pre-Check 時 `vgc` 應設為 Automatic。因此 `vgc` 的啟動類型與缺失的 `vgk` 註冊，構成可重現的安裝／服務註冊失配。
- `vgc.exe` 與 `vgk.sys` 存在於標準 Vanguard 安裝目錄，版本一致且 Authenticode 簽章有效。
- 目前可確定失敗發生在本機 League Client 與 Vanguard client/driver 的連接層，不是一般 Riot 登入或 Internet 連線失敗。Vanguard 自身的 `.log` 是受保護的二進位格式，精確內部子原因只能由 Riot 的診斷工具或客服解碼。

## 修復順序

官方 VAN 59 順序是：完整重啟 Riot Client、移除並重裝 Vanguard、再重裝遊戲。此機實際有效的做法如下。

1. 用 Vanguard 官方解除安裝程式完整移除，重開機，再由 Riot Client 重裝。重裝後 `vgk` 應為 `SYSTEM_START`，`vgc` 應為 `AUTO_START`。
2. 若重裝發生在某次 Windows 開機之後，要再完整重開機一次。只手動啟動 `vgk` 與 `vgc` 不夠：`vgk` 未經過系統開機載入時，League Client 可能短暫顯示 `VGC connect+login OK`，隨後 `vgc` 以 exit code `57` 結束。
3. 將 `C:\Windows\vgkbootstatus.dat` 改名保留備份，確認 `vgc` 為 Automatic，然後再完整重開機。新開機後會重建 `vgkbootstatus.dat`。
4. 成功標準：League Client 依序記錄 `VGC connect`、`VGC login`、`VGC connect+login OK` 與 `Successfully logged in to Vanguard client`；監看超過一分鐘，沒有 7023、exit code 57 或 Vanguard disconnect；`vgk` 與 `vgc` 持續 Running，exit code 為 `0`。

不要只把 `vgc` 改成 Automatic 就當作修好，這不足以補回缺失的 `vgk` 註冊。也不要手工猜測並建立 `vgk` 的 registry 或 service 參數。

## 排除項目（已查，不是根因）

- `DevOverrideEnable` 不存在；Driver Verifier 未啟用；BCD 無 `testsigning`／`nointegritychecks`／`flightsigning`；Winsock 無 Bonjour `mdnsNSP.dll`。
- Defender 與 Code Integrity 無 Vanguard 封鎖事件。
- Radmin VPN 與 ZeroTier：暫停後未做 League 連線測試，恢復後經正確開機仍修復，因此沒有證據認定它們是根因。
- Secure Boot 關閉，League Client 報告 TPM 2.0 為開啟，本次 VAN 57 已在此狀態下修復，所以 Secure Boot 不是直接原因。VBS/HVCI 未運行。Secure Boot 可能在修復後導致另一個 security/restriction code，但官方 VAN 59 流程未列為直接成因，目前也沒有 Code Integrity 封鎖證據。
