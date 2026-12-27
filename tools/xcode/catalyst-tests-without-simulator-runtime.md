---
title: 沒有安裝 iOS Simulator runtime 時，怎麼驗證 iOS app
scope: tools/xcode
status: active
updated: 2026-12-28
tags: [xcode, catalyst, simulator, xcodebuild]
---

Mac 只有 Simulator SDK、沒有 runtime 時，仍可編譯 Simulator 版本；測試改在 Mac Catalyst 上跑（app 要支援）。兩步都直接加 `CODE_SIGNING_ALLOWED=NO`：

```sh
# 1. 確認 iOS 版本編得過
xcodebuild build-for-testing -project <App>.xcodeproj -scheme <Scheme> \
  -destination 'generic/platform=iOS Simulator' -derivedDataPath <暫存>/sim \
  -jobs 2 ARCHS=arm64 CODE_SIGNING_ALLOWED=NO

# 2. 在 Catalyst 上跑 app-hosted 測試
xcodebuild test -project <App>.xcodeproj -scheme <Scheme> \
  -destination 'platform=macOS,variant=Mac Catalyst' -derivedDataPath <暫存>/catalyst \
  -jobs 2 -parallel-testing-enabled NO -enableCodeCoverage NO CODE_SIGNING_ALLOWED=NO \
  -only-testing:<Target>/<TestClass>
```

- 不依賴 app 的邏輯放在 Swift package，用 `swift test --package-path <pkg>` 跑，最快；沒有 Mac 時見 [Linux 上測 Swift package](../../domains/swift/swift-package-tests-on-linux.md)。
- 多個 agent 同時編譯會讓機器負載破百。由一個 session 統一建置，其他只做 `swiftc -parse`。
