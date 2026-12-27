---
title: 在 Linux 測 iOS 專案的 Swift package：`String(localized:)` 編譯失敗
scope: domains/swift
status: active
updated: 2026-12-28
tags: [swift, linux, swiftpm, ios, testing]
---

在 Linux（例如 Swift 容器）跑 iOS app 的獨立 Swift package 測試時，`String(localized:)` 不受支援，會編譯失敗。把 package 複製到暫存目錄，只在副本把那幾行換成一般字串，不動原工作樹。

**未驗證：** 多個 agent 在同一台平行跑時出現 `~/.cache/org.swift.swiftpm/repositories/<套件>: No such file or directory` 接著 `error: fatalError`，推測是共用的 SwiftPM 快取互相干擾，可試各用自己的 `--cache-path`。
