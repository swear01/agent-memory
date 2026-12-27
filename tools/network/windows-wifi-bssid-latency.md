---
title: Windows 回查喚醒後連到哪個 BSSID（Netwtw10 事件 7021），與 Intel AX200 漫遊積極度的登錄值
scope: tools/network
status: active
updated: 2026-12-28
tags: [windows, wifi, bssid, roaming, intel-ax200, driver]
---

測試紀錄與分享時只用代號區分節點，不寫實際 SSID、BSSID 與每輪數字。

回查喚醒後的基地台選擇：用 Windows 系統記錄中的 Power-Troubleshooter 事件 1 和 Netwtw10 的「return from D3」確認喚醒與無線裝置恢復時間，再對齊附近的 Netwtw10 事件 7021。

- 事件文字沒有 BSSID 時，先手動切換已知節點，以介面狀態確認切換前後的 BSSID，再比對各自對應事件的原始資料。只有不同已知節點都能重現對應關係時，才用相同驅動版本與事件格式回查歷史節點。
- 原始資料的欄位位置可能隨格式或版本改變。
- 同一時段可能有多筆 7021 遙測。重建連線次數或切換順序時，要另外核對 WLAN-AutoConfig 的連線與斷線記錄。
- 即使辨認出節點，也只能說明事件與該節點有關；無法據此還原驅動選擇候選節點的評分。

## Intel AX200 漫遊積極度

- 位置：裝置管理員 → AX200 內容 → 進階 → 漫遊積極度。驅動 24.20.2.1 的對應：「3. 中」是登錄值 2，「4. 中高」是 `RoamAggressiveness=3`。其他版本要自己讀回確認。
- 套用或還原後 Wi-Fi 會重新連線。喚醒後的選台與延遲是否改善未驗證；用上面的方法在睡眠前與自然喚醒後各測幾輪，不能只憑設定值判斷。

私人細節：用 `qmd.sh --private` 搜尋「AX200」。
