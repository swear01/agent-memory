---
title: Windows Wi-Fi 延遲測試要記錄目前連到的 BSSID
scope: tools/network
status: active
updated: 2026-12-11
---

同一 SSID 下有多個基地台時，Windows 更新驅動或重新連線可能同時換到另一個 BSSID。比較更新前後的延遲，每輪測試前後都用 `netsh wlan show interfaces` 記下實際連線的 BSSID、頻道與 RSSI，並區分閒置和下載中的延遲。`netsh wlan show networks mode=bssid` 列出附近可用的節點，實際連到哪一個要看介面狀態。

若驅動與 BSSID 同時改變，先固定驅動版本、裝置位置、測試端點和下載速率，分別連到兩個節點，在同一負載下比較閘道與外網的延遲和丟包。切回原節點再核對 BSSID 並重測。若差異隨節點切換而重現，就能確認在這組條件下節點選擇影響延遲；要量出驅動本身的效果，仍須在同一節點比較兩個版本。

測試結果只需用代號區分節點。共享記憶省略實際 SSID、BSSID 與每輪數字。
