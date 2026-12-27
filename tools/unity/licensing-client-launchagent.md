---
title: 多個 Unity Editor 同時失去授權連線：讓 Licensing Client 用 LaunchAgent 常駐
scope: tools/unity
status: active
updated: 2026-12-28
---

# 多個 Unity Editor 同時失去授權連線

- **症狀：** macOS 上多個 Editor 同時出現 "Connection to Unity license client" 失敗。
- **原因：** Editor 啟動時若 `/tmp/Unity-LicenseClient-<user>.sock` 不存在，會自己從 `Unity.app/Contents/Helpers/UnityLicensingClient.app` 啟動 client。那個 client 隨該 Editor 結束而消失，其他連到它的 Editor 一併掉線。
- **修法：** 建 `~/Library/LaunchAgents/<label>.plist`，執行 `/Applications/Unity Hub.app/Contents/Frameworks/UnityLicensingClient_V1.app/Contents/MacOS/Unity.Licensing.Client --namedPipe Unity-LicenseClient-<user>`，設 `RunAtLoad`、`KeepAlive`、`ThrottleInterval=1`、`ProcessType=Background`。Hub 版 bundle 設了 LSUIElement/LSBackgroundOnly，沒有 Dock 圖示。
- **剩下的空窗：** client 沒有常駐選項，最後一個 session 結束就自行退出（log 有「Last active session ended」），由 launchd 約 1–2 秒內重啟。空窗內啟動的 Editor 仍會自己開一個 client；若別的 Editor 剛好連上它，風險仍在。
- **可忽略的訊息：** Editor 端的 "Access token is unavailable; failed to update" 和 client 端的 "401 Token not found in cache"，只要同一份 log 之後 resolve entitlement 與 update license 成功就無害（Unity Personal）。
- Hub 更新若搬動 client 路徑，要更新 plist。
- **復原：** `launchctl bootout gui/$(id -u) ~/Library/LaunchAgents/<label>.plist`，再刪掉該 plist。

`--namedPipe` 與閒置退出是實測結果，官方文件（licensing ClientConfig）沒有記載。

私人細節：用 qmd.sh --private 搜尋「Unity Licensing」
