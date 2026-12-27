---
title: gh run download 在 CI 裡很慢：卡在 list-artifacts，不是檔案大小
scope: tools/github
status: active
updated: 2026-12-28
tags: [github-actions, ci, artifact, gh]
---

# `gh run download` 在 CI 裡很慢

`gh run download` 的慢樣本曾卡在 list-artifacts 的 TLS handshake。用 upload 步驟輸出的 artifact ID 直接 GET，並驗 ZIP SHA-256，可避開查詢；慢 runner 仍可能卡在校驗或解包。

HAPI 的 CI 計時實例：[iOS 模擬器](../xcode/github-hosted-simulator-timing.md)、[Android Gradle](../gradle/android-ci-emulator-and-cache.md)、[Swift 測試](../../domains/swift/xctest-xcresult-and-swiftui-pitfalls.md)。

私人細節：私人庫 `projects/hapi/fork-ci-notes.md`
