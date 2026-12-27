---
title: Swift 測試偶發失敗：大量主控台輸出、AsyncStream 與 actor single-flight
scope: domains/swift
status: active
updated: 2026-12-28
tags: [swift, xctest, flaky, ci, asyncstream, sse]
---

- 把固定等待改成條件等待時，用來驗證「一段時間內狀態不變」的等待不能改，例如「展開後 400 毫秒仍保有焦點」。
- **測試不要把大段 JSON 印到主控台。** 改成單行摘要後，一個捲動測試中位數從 27.9 秒降到 5.2 秒（無法證明停頓全由輸出造成）。完整資料放 `.xcresult` 附件。
- **AsyncStream 的 yield 與接收側完成寫入是兩個事件。** SSE 測試要驗證消費者收到的資料時，同時等待游標和收件條件。停止後等 idle，再檢查順序、內容與重複收件。用故意延遲最後一筆和注入額外一筆作正反驗證。

結果核對、分片與 SwiftUI 重繪見 [XCTest 與 SwiftUI](xctest-xcresult-and-swiftui-pitfalls.md)。

## Actor single-flight 測試偶發發出第二次請求

兩次 state read、`Task.yield()` 或同優先序工作，都不能證明另一個 `Task` 已加入 in-flight 操作；production 實作正確時，依賴 FIFO 排程的測試仍會偶發失敗。

1. 測試用接受 `isolated <受測 actor>` 參數的區域 async 函式。
2. 先建立負責放行回應的 `Task`，閉包內明確引用該 isolated actor（例如讀它的一個屬性），再直接 `await` 受測的方法。

放行用的 task 繼承同一 actor isolation，必須等目前的呼叫加入 in-flight task 並 suspend 才能執行，順序因此固定。保留精確的一次請求斷言；mock 多準備一個回應，失去 coalescing 的實作就會明確失敗而不是掛住。不要改成 sleep、重試 CI、放寬請求數，或為測試增加 production callback。
