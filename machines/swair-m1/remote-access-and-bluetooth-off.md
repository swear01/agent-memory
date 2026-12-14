---
name: swair-m1-remote-access-and-bluetooth-off
title: Swair-M1 只能透過 Grok Bot 遠端操作；藍牙刻意關閉
scope: machines/swair-m1
status: active
updated: 2026-12-14
---

- 從 SwairM5 連不到 `Swair-M1.local` 的 SSH（port 22 拒絕連線），它也不在 hapi 機群裡。要在這台執行指令，就在 Grok Bot 傳訊息給「電腦操作」Bot（它之前也在這台處理過 OBS 錄影上傳）。
- 2026-12-14 起刻意把藍牙關掉，避免它的 Continuity BLE 連線打斷 SwairM5 的藍牙耳機（見 [[bluetooth-a2dp-nosync-airplay-receiver]]）。已用 Homebrew 裝好 `blueutil`：`blueutil -p 1` 開、`blueutil -p 0` 關。這台需要藍牙裝置時要先重開藍牙，SwairM5 那邊的耳機斷線問題可能會再出現。
