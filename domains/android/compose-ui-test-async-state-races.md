---
title: Compose UI 測試的 waitUntil 偶發逾時：內容永遠不出現、App 卻閒著，是狀態更新遺失
scope: domains/android
status: active
updated: 2026-12-28
tags: [android, compose, instrumentation, flaky, coroutines, dispatcher]
---

在 Compose 1.8.1、GitHub hosted runner 的 API 36 模擬器上查得。

## 內容永遠不出現，App 卻閒著

- 症狀：點開一個區塊後，兩段內容各自在背景計算，`waitUntil` 等 10 秒逾時。
- 判斷：畫面結構顯示區塊已展開、一段正常、另一段是空的，所以不是點擊落空；thread dump 裡背景和主執行緒都閒著，所以不是算得慢，加長逾時沒有用。
- 修法：背景算完後直接回主執行緒設定 state，中間不再經過 Compose 的 effect 排程。修正前 600 輪失敗 3 輪，修正後 1200 輪 0 次。確切是哪一層漏掉更新沒有證實，3 次失敗都在同一台 runner。

## 重現方法比次數重要

- 一次同時準備 40 份內容跑 600 輪，一次都沒失敗；反覆展開、收合同一個區塊才重現。第一種壓測沒結果時，換成更接近原測試的操作，不要只加輪數。

## 試過無效

- 測試 rule 改用 `StandardTestDispatcher`：1.8.1 上 40 次全部逾時，預設 dispatcher 40 次全過。AndroidX 1.10 起才正式支援。
- 斷言前先捲動到目標：沒有幫助，每次還慢約 33 ms。

## 取證

- job log 的 stack 會被截斷，看不出是哪一個 `waitUntil`。完整行號在 JUnit XML 裡，重跑前先下載。
- 人為加 CPU 負載會冒出 CI 從未出現過的 Compose runtime 錯誤（例如 `SlotTable` 的 `ArrayIndexOutOfBounds`）。先查 CI 歷史，不要混在一起修。

相關：[Android CI 與 Gradle 快取](../../tools/gradle/android-ci-emulator-and-cache.md)
