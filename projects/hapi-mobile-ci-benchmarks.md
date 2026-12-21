---
title: HAPI mobile CI benchmark pitfalls
scope: projects/hapi-mobile-ci-benchmarks
project: hapi
status: active
created: 2026-12-11
updated: 2026-12-22
tags: [hapi, ci, github-actions, xcode, gradle]
---

HAPI mobile CI 計時的通用陷阱。量 iOS 模擬器或 Xcode 時看 [iOS 模擬器與 Xcode 計時](hapi-ios-simulator-timing.md)；Android 與 Gradle 快取看 [Android Gradle CI](hapi-android-gradle-ci.md)；Swift 測試與 app 效能看 [Swift 測試工具與效能](hapi-swift-test-tooling.md)。

## 比較對象與階段劃分
- 用 attempt 和 job ID 固定比較對象。分開量 runner 等待、build、裝置就緒、實際 suite、Xcode 收尾和結果上傳。
- 沒有 runner、沒有 steps 而被取消時，查 check annotations。沒有 `needs` 的 checks 可以同時等 runner。
- 遇到 `The job was not acquired by Runner of type hosted even after multiple attempts`，不要把取消時間算成測試執行時間。
- 分開報 workflow 牆鐘與 Mac jobs 啟動到結束的加總。
- 兩組預估 suite 時間相同，仍可能受 worker 啟動／收尾波動影響。

## 產物下載
- 把產物 API lookup、傳輸、校驗與解包分開計時。
- 舊版 `gh run download` 的慢樣本卡在 list-artifacts TLS handshake。新版按 upload output 的 artifact ID 直接 GET 並驗證 ZIP SHA-256，避開 lookup；但慢 runner 仍可能卡在 ZIP 校驗或解包。
- 不能把整步時間歸因到壓縮包大小或 checksum。

## 計時期間的排隊與汙染
- 任何占用 macOS runner 的工作都會讓其他 job 排隊，包括自己開的 probe 和 main 上的 release。fork 的 macOS 並行約 5 台。
- 每輪都要檢查關鍵 job 的 queue，並列出同一時段 fork 裡所有在跑的 run。被汙染的輪次作廢或另外標示。
- 查找 series 程序時不要用 `pgrep -f`／`pkill -f` 比對字串，否則可能比對到自己的 shell 命令列，把自己殺掉（exit 144）。

## 推送實驗分支
- HAPI 的 pre-push hook 要求 HEAD 以本機 `upstream/main` 為基底。fetch 之後，故意固定舊基底的 fork 實驗分支會被擋下。
- 只有確定這是實驗分支時，才用 `--no-verify` 推送，並在回報中寫明。
