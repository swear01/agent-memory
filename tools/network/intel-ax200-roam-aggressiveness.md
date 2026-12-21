---
title: Intel AX200 漫遊積極度設定與還原
scope: tools/network
status: active
created: 2026-12-11
updated: 2026-12-22
tags: [intel-ax200, wifi, roaming, windows, driver]
---

# Intel AX200 漫遊積極度設定

驅動 24.20.2.1 的對應：從「3. 中」（登錄值 2）調到「4. 中高」（`RoamAggressiveness=3`）。這組對應是在此版本讀回確認的。

目前這台已從「3. 中」調到「4. 中高」，套用後已確認 Wi-Fi 重新連線。喚醒後的選台與延遲是否改善尚未驗證，不能只憑設定值判斷。

驗證：在裝置管理員的 AX200 內容 → 進階 → 漫遊積極度讀回設定。睡眠前與自然喚醒後，用 `netsh wlan show interfaces` 記下目前 BSSID、RSSI 與頻道。固定裝置位置、下載速率與測點，比較閘道與外網的閒置與下載中延遲。重複幾輪，記下各輪連到哪個節點與對應延遲，再判斷選台是否改善。測試方法見 [[windows-wifi-bssid-latency]]。

還原：在同一進階頁改回「3. 中」並套用，等待 Wi-Fi 重新連線。讀回確認這版驅動的登錄值已回到 2，再用相同的睡眠喚醒測法比對。
