---
title: Claude 桌面版 iOS Simulator 面板在新 session 自動彈出
scope: tools/claude-desktop
tool: Claude desktop app
machine: SwairM5
status: active
confidence: high
updated: 2026-12-25
tags: [claude-desktop, ios-simulator, xcode, hapi]
---

## 症狀
- 在含 iOS 專案的 repo（如 `hapi`，有 `ios/*.xcodeproj`）開新 session，Simulator 面板自動打開，但沒有任何裝置在執行。
- App 的 `main.log` 有 `[Simulator] Xcode's components are not installed yet`。

## 原因
兩個條件同時成立：啟動時的 repo 掃描把 session 標成 `ios_app`（trigger `project_scan`），而且 Xcode 更新後元件沒裝完。session 之後切換資料夾，標記仍會保留。

## 處理
- 使用者不開發 iOS，已自行關閉 Settings 的「iOS Simulator」（`claudeIosSimulatorAccessEnabled: false`）。這是刻意的：Claude 的模擬器工具不可用時不要當成故障，也不要重新打開。
- 此開關屬安全類，`ccd_settings` 工具改不了，由使用者在介面操作；不要直接改設定檔。
- 沒有找到排除單一 repo 或關閉掃描的選項；不要為此刪除 `ios/`。
- 元件未裝完時，`sudo xcodebuild -runFirstLaunch` 可補裝。`xcrun simctl list` 也可能觸發安裝，並非純唯讀。

## 確認
- `claude_desktop_config.json` 的 `preferences.claudeIosSimulatorAccessEnabled` 為 `false`。
- 元件裝好後，`main.log` 出現 `Xcode's components are installed`。
