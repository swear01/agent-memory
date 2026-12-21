---
title: Bluetooth A2DP NoSync / L2CAP flush no-sound triage and AirPlay Receiver disable
scope: machine
machine: swairM5
tags: [macOS, bluetooth, audio, A2DP, coreaudiod, AirPlay, N1]
status: active
updated: 2026-12-22
---

在 `SwairM5`（`Mac17,3`、Apple N1、macOS `27.2.1`）使用藍牙耳機（實測為 `OPPO Enco Air4（新声版）`）時，若出現「已連線、音量正常但斷音或完全無聲」，先檢查 `bluetoothd` 的 log。zsh 的 `log` 是內建指令，要用 `/usr/bin/log show`。

## 症狀與觸發源

- 典型 log：`A2DP packet flushed: L2CAP (chip) flush occured`、`Audio Queue full`。`A2DP LinkQualityReport` 的 `ReTx` 高達 **80%–90%**，多數為 `NoSync`，即使 `RSSI -44 ~ -63 dBm` 且 `CoexDenial = 0`。
- 觸發源一：`com.apple.rapportd` 對同 Apple 帳號的另一台 Mac（`MacBookAir10,1`，`68E451C7-A43A-5454-C93C-E6EAF19C5477`）建立 BLE / `ScalablePipe`（`PSM:0x0081`、`wp.continuity`）連線時，會在同一秒觸發 `L2CAP (chip) flush`，並把 A2DP `ReTx` 從約 20% 推升並鎖在 **85%–90%**。
- 觸發源二：`knowledge-agent`（CoreDuet，`com.apple.coreduet.fetch-source-device-id`）透過 `rapportd` CLink `BTPipe` 對 `MacBookAir10,1`（藍牙名 `Swair M1 (7)`）開 BLE 連線。連線 5 秒後即斷，但 A2DP `ReTx` 從約 22% 跳到約 88%，並停在高位，不會自行恢復。

## 已試過的設定

- 關閉接力（Handoff）與通用控制，可阻止 `rapportd` 背景建立 `ScalablePipe` BLE 連線。但擋不住觸發源二的 CLink `BTPipe` 路徑。指令：
  - `defaults -currentHost write com.apple.coreservices.useractivityd ActivityAdvertisingAllowed -bool false`
  - `defaults -currentHost write com.apple.coreservices.useractivityd ActivityReceivingAllowed -bool false`
  - `defaults write com.apple.universalcontrol Disable -bool true`
  - `defaults write com.apple.universalcontrol DisableMagicEdges -bool true`
  - `killall useractivityd UniversalControl rapportd`
- 關閉 AirPlay 接收器，可減少背景無線排程與 BLE proximity 競爭：`defaults write com.apple.controlcenter AirplayRecieverEnabled -bool false && killall ControlCenter AirPlayUIAgent`。驗證：`defaults read com.apple.controlcenter AirplayRecieverEnabled` 回傳 `0`。這不影響 Mac 主動 AirPlay 輸出、AirDrop、Sidecar 與 iPhone Mirroring。
- 在 SwairM5 的「終端機」執行 `blueutil --unpair dc-36-9f-c0-db-ca` 無效。`bluetoothd` 有收到 `CBClassicMsgIdPairingAgentUnpair` 且沒有報錯，但 `Swair M1 (7)` 仍留在已配對清單。推測是同 Apple 帳號經 iCloud 同步的配對，未驗證。系統設定的「我的裝置」也不會列出 Mac 對 Mac 的配對。
- 根本解可能是解除與該 Mac 的藍牙配對（CLink BTPipe 需要 PairedBT），或關掉那台 Mac 的藍牙。

## 暫時復原與目前處置

- `sudo killall coreaudiod bluetoothd` 可立即重置音訊與藍牙佇列，`ReTx` 暫時降到 `10%–21%`。但若 `rapportd` 仍在連線，數分鐘後會再次升高。
- 目前處置：把 Swair-M1 的藍牙關掉（見 [[remote-access-and-bluetooth-off]]）。要重開時在 Swair-M1 執行 `blueutil -p 1`（那台已用 Homebrew 裝好 `blueutil`）。關閉後耳機重連，重傳率每分鐘平均約 22–26%，`A2DP packet flushed` 不再出現。

## 麥克風與權限

- 需要麥克風時，把系統預設輸入改為 `MacBook Air的麥克風`（48 kHz）。這樣藍牙耳機不會因 Discord／瀏覽器觸發 16 kHz HFP 輸入切換而中斷 A2DP。若仍頻繁 `NoSync`，也要檢查手機端是否開啟雙設備連線。
- Claude 桌面 app 的子程序沒有藍牙 TCC 權限（`tccd` 拒絕 `com.anthropic.claude-code` 的 `kTCCServiceBluetoothAlways`）。所以 `blueutil` 和 IOBluetooth 程式從 Claude 執行會被擋（exit 134）。要請使用者在系統「終端機」執行。
