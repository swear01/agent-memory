---
title: Bluetooth A2DP NoSync / L2CAP flush no-sound triage and AirPlay Receiver disable
scope: machine
machine: swairM5
tags: [macOS, bluetooth, audio, A2DP, coreaudiod, AirPlay, N1]
status: active
updated: 2026-12-14
---

在 `SwairM5`（`Mac17,3`、Apple N1、macOS `27.2.1`）使用藍牙耳機（實測為 `OPPO Enco Air4（新声版）`）時，若出現「已連線、音量正常但斷音或完全無聲」，先以 `/usr/bin/log show` 檢查 `bluetoothd`（注意 zsh 中 `log` 為內建指令，須用 `/usr/bin/log`）：

- 典型日誌症狀：`A2DP packet flushed: L2CAP (chip) flush occured`、`Audio Queue full`，且 `A2DP LinkQualityReport` 顯示 `ReTx` 高達 **80%–88%**（絕大多數為 `NoSync`，即使 `RSSI -57 ~ -63 dBm` 且 `CoexDenial = 0`）。
- 暫時復原：`sudo killall coreaudiod bluetoothd` 可立即重置音訊與藍牙佇列（實測 `ReTx` 可暫時降至 `10%–21%`），但若底層排程或雙設備搶連線仍在，數分鐘後可能再次升高。
- 永久設定調整（2026-12-14 已套用）：關閉 AirPlay 接收器以減少背景無線排程與 BLE proximity 競爭：
  - `defaults write com.apple.controlcenter AirplayRecieverEnabled -bool false && killall ControlCenter AirPlayUIAgent`
  - 驗證：`defaults read com.apple.controlcenter AirplayRecieverEnabled` 回傳 `0`（不影響 Mac 主動 AirPlay 輸出、AirDrop、Handoff、Sidecar 與 iPhone Mirroring）。
- 麥克風建議：若需要麥克風，將系統預設輸入改為 `MacBook Air的麥克風`（48 kHz），避免藍牙耳機同時掛著 16 kHz HFP 輸入被 Discord／瀏覽器觸發切換而中斷 A2DP；若仍頻繁 `NoSync`，也需檢查手機端是否開啟雙設備連線。
