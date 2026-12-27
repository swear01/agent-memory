---
title: "macOS 藍牙耳機已連線卻斷音或無聲：Continuity BLE 觸發 A2DP flush"
scope: tools/macos
status: active
updated: 2026-12-28
tags: [macOS, bluetooth, A2DP, NoSync, rapportd, Continuity, AirPlay, blueutil]
---

# macOS 藍牙耳機已連線卻斷音或無聲：Continuity BLE 觸發 A2DP flush

實測：M5 MacBook Air（Apple N1）、macOS 27.2.1、TWS 耳機。zsh 的 `log` 是內建指令，要用 `/usr/bin/log show`。

## 症狀與觸發源

- 音量正常但斷音或完全無聲。`bluetoothd` log 出現 `A2DP packet flushed: L2CAP (chip) flush occured`、`Audio Queue full`；`A2DP LinkQualityReport` 的 `ReTx` 高達 80%–90%，多數是 `NoSync`，即使 RSSI 正常、`CoexDenial = 0`。
- 觸發源一：`rapportd` 對同 Apple 帳號的另一台 Mac 建立 BLE `ScalablePipe`（`wp.continuity`），同一秒觸發 flush，`ReTx` 從約 20% 升到 85%–90% 並停在高位。
- 觸發源二：`knowledge-agent`（CoreDuet）經 `rapportd` 的 CLink `BTPipe` 連另一台 Mac。5 秒後連線就斷，`ReTx` 卻不會自行恢復。

## 做法

1. 暫時復原：`sudo killall coreaudiod bluetoothd`，`ReTx` 降到 10%–21%；`rapportd` 仍在連線的話，數分鐘後會再升高。
2. 關閉接力與通用控制可擋觸發源一，擋不住觸發源二：
   - `defaults -currentHost write com.apple.coreservices.useractivityd ActivityAdvertisingAllowed -bool false`（`ActivityReceivingAllowed` 同）
   - `defaults write com.apple.universalcontrol Disable -bool true`（`DisableMagicEdges` 同）
   - `killall useractivityd UniversalControl rapportd`
3. 關閉 AirPlay 接收器可減少背景無線競爭：`defaults write com.apple.controlcenter AirplayRecieverEnabled -bool false && killall ControlCenter AirPlayUIAgent`（key 的拼字就是 `Reciever`）。不影響主動 AirPlay 輸出、AirDrop、Sidecar 與 iPhone Mirroring。
4. 實測有效：把另一台 Mac 的藍牙關掉，耳機重連後 `ReTx` 平均約 22%–26%，不再出現 `A2DP packet flushed`。
5. `blueutil --unpair` 對同 Apple 帳號的 Mac 配對無效：沒有報錯，但裝置仍在清單。推測是 iCloud 同步的配對，未驗證。

## 權限

- 從 Claude 桌面 app 的子程序跑 `blueutil` 或 IOBluetooth 程式會被 TCC 擋（exit 134），要在系統「終端機」執行。

私人細節：用 qmd.sh --private 搜尋「藍牙耳機 另一台 Mac」
