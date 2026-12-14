---
title: Bluetooth A2DP NoSync / L2CAP flush no-sound triage and AirPlay Receiver disable
scope: machine
machine: swairM5
tags: [macOS, bluetooth, audio, A2DP, coreaudiod, AirPlay, N1]
status: active
updated: 2026-12-14
---

在 `SwairM5`（`Mac17,3`、Apple N1、macOS `27.2.1`）使用藍牙耳機（實測為 `OPPO Enco Air4（新声版）`）時，若出現「已連線、音量正常但斷音或完全無聲」，先以 `/usr/bin/log show` 檢查 `bluetoothd`（注意 zsh 中 `log` 為內建指令，須用 `/usr/bin/log`）：

- 典型日誌症狀：`A2DP packet flushed: L2CAP (chip) flush occured`、`Audio Queue full`，且 `A2DP LinkQualityReport` 顯示 `ReTx` 高達 **80%–90%**（絕大多數為 `NoSync`，即使 `RSSI -44 ~ -63 dBm` 且 `CoexDenial = 0`）。
- 已驗證的真正觸發源（2026-12-14）：`com.apple.rapportd` 對同 Apple 帳號的另一台 Mac（`MacBookAir10,1`、`68E451C7-A43A-5454-C93C-E6EAF19C5477`）建立 BLE / `ScalablePipe`（`PSM:0x0081`、`wp.continuity`）連線時，會在同一秒觸發 `L2CAP (chip) flush` 並將 A2DP `ReTx` 從 ~20% 推升鎖死至 **85%–90%**。
- 永久設定調整（2026-12-14 已套用並驗證）：
  1. 關閉接力（Handoff）與通用控制（Universal Control）以阻止 `rapportd` 背景建立 `ScalablePipe` BLE 連線：
     - `defaults -currentHost write com.apple.coreservices.useractivityd ActivityAdvertisingAllowed -bool false`
     - `defaults -currentHost write com.apple.coreservices.useractivityd ActivityReceivingAllowed -bool false`
     - `defaults write com.apple.universalcontrol Disable -bool true`
     - `defaults write com.apple.universalcontrol DisableMagicEdges -bool true`
     - `killall useractivityd UniversalControl rapportd`
     - 驗證：套用後 7.5 分鐘內 `A2DP packet flushed` 由 **692 次降至 3 次**，`ReTx` 穩定維持 **10.2%–21.8%**（`NoSync` 4–11/s）。
  2. 關閉 AirPlay 接收器以減少背景無線排程與 BLE proximity 競爭：
     - `defaults write com.apple.controlcenter AirplayRecieverEnabled -bool false && killall ControlCenter AirPlayUIAgent`
     - 驗證：`defaults read com.apple.controlcenter AirplayRecieverEnabled` 回傳 `0`（不影響 Mac 主動 AirPlay 輸出、AirDrop、Sidecar 與 iPhone Mirroring）。
- 暫時復原：`sudo killall coreaudiod bluetoothd` 可立即重置音訊與藍牙佇列（實測 `ReTx` 可暫時降至 `10%–21%`），但若 `rapportd` 仍在連線，數分鐘後會再次升高。
- 麥克風建議：若需要麥克風，將系統預設輸入改為 `MacBook Air的麥克風`（48 kHz），避免藍牙耳機同時掛著 16 kHz HFP 輸入被 Discord／瀏覽器觸發切換而中斷 A2DP；若仍頻繁 `NoSync`，也需檢查手機端是否開啟雙設備連線。
- 再發（2026-12-14 22:03）：上述設定仍在，但 `knowledge-agent`（CoreDuet，`com.apple.coreduet.fetch-source-device-id`）仍透過 `rapportd` CLink `BTPipe` 對同一台 `MacBookAir10,1`（藍牙名 `Swair M1 (7)`）開 BLE 連線；連線 5 秒後即斷，但 A2DP `ReTx` 從 ~22% 跳到 ~88% 並停在高位、不會自行恢復。關接力／通用控制擋不住這條路徑；根本解是解除與該 Mac 的藍牙配對（CLink BTPipe 需要 PairedBT）或關掉那台 Mac 的藍牙。
- 解除配對無效（2026-12-14 已驗證）：在 SwairM5 的「終端機」執行 `blueutil --unpair dc-36-9f-c0-db-ca`，`bluetoothd` 有收到 `CBClassicMsgIdPairingAgentUnpair` 且沒有報錯，但 `Swair M1 (7)` 仍留在已配對清單（推測是同 Apple 帳號經 iCloud 同步的配對，未驗證）。系統設定的「我的裝置」也不會列出 Mac 對 Mac 的配對。
- Claude 桌面 app 的子程序沒有藍牙 TCC 權限（`tccd` 拒絕 `com.anthropic.claude-code` 的 `kTCCServiceBluetoothAlways`），所以 `blueutil` 和 IOBluetooth 程式從 Claude 執行會被擋（exit 134）；要請使用者在系統「終端機」執行。
- 最後處置（2026-12-14 22:30）：透過 Grok Bot「電腦操作」把 Swair-M1 的藍牙關掉（那台已用 Homebrew 裝好 `blueutil`；要重開就執行 `blueutil -p 1`）。已驗證：耳機重連後 22:44–22:54 這 10 分鐘，重傳率每分鐘平均 22–26%，`A2DP packet flushed` 0 次，也沒有任何 BLE 連線事件。詳見 [[swair-m1-remote-access-and-bluetooth-off]]。
