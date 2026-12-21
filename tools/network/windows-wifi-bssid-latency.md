---
title: Windows Wi-Fi 延遲測試要記錄目前連到的 BSSID
scope: tools/network
status: active
updated: 2026-12-22
---

同一 SSID 下有多個基地台時，Windows 更新驅動或重新連線可能同時換到另一個 BSSID。比較更新前後的延遲時，每輪測試前後都用 `netsh wlan show interfaces` 記下實際連線的 BSSID、頻道與 RSSI，並分開記錄閒置與下載中的延遲。`netsh wlan show networks mode=bssid` 只列出附近可用的節點，要以介面狀態確認實際連到哪一個。

若驅動與 BSSID 同時改變，先固定驅動版本、裝置位置、測試端點和下載速率，分別連到兩個節點，在同一負載下比較閘道與外網的延遲和丟包。切回原節點，核對 BSSID 後重測。差異隨節點切換而重現時，才可認定在這組條件下節點選擇影響延遲。要量出驅動本身的效果，仍須在同一節點比較兩個版本。

測試紀錄與分享時只用代號區分節點，不寫實際 SSID、BSSID 與每輪數字。

回查喚醒後的基地台選擇：用 Windows 系統記錄中的 Power-Troubleshooter 事件 1 和 Netwtw10 的「return from D3」確認喚醒與無線裝置恢復時間，再對齊附近的 Netwtw10 事件 7021。

- 事件文字沒有 BSSID 時，先手動切換已知節點，以介面狀態確認切換前後的 BSSID，再比對各自對應事件的原始資料。只有不同已知節點都能重現對應關係時，才用相同驅動版本與事件格式回查歷史節點。
- 原始資料的欄位位置可能隨格式或版本改變。
- 同一時段可能有多筆 7021 遙測。重建連線次數或切換順序時，要另外核對 WLAN-AutoConfig 的連線與斷線記錄。
- 即使辨認出節點，也只能說明事件與該節點有關；無法據此還原驅動選擇候選節點的評分。

Intel AX200 的漫遊積極度設定見 [[intel-ax200-roam-aggressiveness]]。
