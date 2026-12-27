---
title: "Claude 桌面版 iOS Simulator 面板在新 session 自動彈出"
scope: tools/claude-desktop
status: active
updated: 2026-12-28
tags: [claude-desktop, ios-simulator, xcode]
---

# Claude 桌面版 iOS Simulator 面板在新 session 自動彈出

## 症狀

- 在含 iOS 專案的 repo（有 `*.xcodeproj`）開新 session，Simulator 面板自動打開，但沒有任何裝置在執行。
- App 的 `main.log` 有 `[Simulator] Xcode's components are not installed yet`。

## 原因

兩個條件同時成立：啟動時的 repo 掃描把 session 標成 `ios_app`（trigger `project_scan`），而且 Xcode 更新後元件沒裝完。session 之後切換資料夾，標記仍會保留。

## 處理

- 要用模擬器：`sudo xcodebuild -runFirstLaunch` 補裝元件。裝好後 `main.log` 出現 `Xcode's components are installed`。`xcrun simctl list` 也可能觸發安裝，並非純唯讀。
- 不需要模擬器：在 Settings 關閉「iOS Simulator」，設定檔的 `preferences.claudeIosSimulatorAccessEnabled` 會變成 `false`。這是安全類開關，`ccd_settings` 工具改不了，要由使用者在介面操作。
- 沒有找到排除單一 repo 或關閉掃描的選項。不要為此刪除 iOS 專案。

私人細節：用 qmd.sh --private 搜尋「Claude 桌面版設定偏好」
