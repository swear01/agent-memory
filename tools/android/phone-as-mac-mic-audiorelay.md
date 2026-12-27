---
title: "用 Android 手機當 Mac 的 Wi-Fi 麥克風：AudioRelay 的方向、斷線與 BlackHole 停用"
scope: tools/android
status: active
updated: 2026-12-28
tags: [audiorelay, blackhole, coreaudiod, microphone, android, macOS]
---

# 用 Android 手機當 Mac 的 Wi-Fi 麥克風：AudioRelay 加 BlackHole

實測：AudioRelay 0.27.5、BlackHole 2ch 0.7.1、Apple Silicon。

1. `brew install --cask audiorelay blackhole-2ch`。BlackHole 需要管理員核准，重開機後 macOS 才列出虛擬裝置。
2. 手機和 Mac 連同一個 Wi-Fi。手機 AudioRelay 選「伺服器 → 麥克風」。Mac AudioRelay 選「播放器」，音訊裝置設為 `BlackHole 2ch`，再點伺服器清單裡的手機；沒出現就輸入手機畫面上的 IP。手機連到 Mac 的伺服器是方向反了。
3. macOS 聲音的輸入選 `BlackHole 2ch`，輸出維持原本的播放裝置。

## 原本能用，後來沒聲音

- 官方說明：免費版麥克風滿一小時後要手動重連，Premium 才移除時限（未實際等滿一小時驗證）。[版本說明](https://community.audiorelay.net/t/audiorelay-0-22/643#p-1114-notes-8)
- 重連：Mac AudioRelay 的「播放器」再點一次手機；還顯示舊連線就先按方形停止鍵。BlackHole 和輸出不用重設。清單找不到手機時，先解鎖手機，確認「伺服器 → 麥克風」還開著。

## 暫時停用虛擬裝置

把 `/Library/Audio/Plug-Ins/HAL/BlackHole2ch.driver` 搬到同層的 `HAL.disabled/`，再 `sudo killall coreaudiod`；搬回來再執行一次就恢復，不用重開機。同目錄的 `ParrotAudioPlugin.driver` 是 Apple 的，不要動。

鎖屏後持續收音與長時間穩定性未測。

私人細節：用 qmd.sh --private 搜尋「AudioRelay BlackHole」
