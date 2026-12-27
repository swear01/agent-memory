---
title: Swift 測試結果核對、XCTest 分片與 SwiftUI 重繪迴圈
scope: domains/swift
status: active
created: 2026-12-11
updated: 2026-12-28
tags: [swift, xctest, swift-testing, performance]
---

Swift 測試與 app 效能的問題，在 Xcode 27.1 上實測。

## 核對結果
- 用 Swift Testing 的主控台比對測試結果時，即使 `tee` 的原始文字，也可能缺少單一測試的通過行。
- 用 `--xunit-output` 的 XML 配對 Swift Testing；用文字另外核對 XCTest、參數化案例數與套件級結果。
- XCTest 分片可用一份 `-only-testing` 類別清單，加上它的 `-skip-testing` 補集，讓新增的類別繼續執行。

## 重複執行與逾時
- 使用 `-test-iterations` 時，實測 XCTest 會把同一方法跑完才換下一項。遇到原有的 runtime skip 只記一次。
- `.xcresult` 根節點的 testsCount 按方法去重，逐次結果要查測試明細及 App PID。
- Xcode 27.1 顯示 exceeded execution time allowance 後又印出 passed，甚至重啟 App 跑完後續案例時，先讀原始 `.xcresult` 的每項結果、測試識別與跳過。
- 逾時後的堆疊可能已在別的測試裡，要對照系統堆疊的實際取樣區間。

## Swift 效能與 SwiftUI 重繪
- 改成 Interactive 優先權後，若某個 UI 測試從 10 多秒變成 40–200 秒以上，先懷疑 App 本身的 SwiftUI 重繪迴圈，再懷疑 CI。
- 實例：sheet 內的 NavigationStack 用 `navigationDestination(isPresented:)` 推入。在同一個程序第一次推入、而且剛開機的模擬器還很忙時，SwiftUI 每一幀都重算被推入的頁面（每秒 120–1000 次，`_printChanges` 顯示 `@self changed`），主執行緒滿載。
- 改用 `NavigationStack(path:)` 加 `navigationDestination(for:)`，並用固定的標記值，不要用每項工具的 id。否則切到相鄰項目時會再推一層。
- 內容、toolbar、safeAreaInset、動畫、equatable、延遲推入都不是原因。
- 主機上的 lldb 連不進模擬器裡的 App（`attach failed: no such process`，加 sudo 也一樣）。所以改在 App 內計數重算次數，超過門檻時印出 `Thread.callStackSymbols`。
- 用 Interactive 搭配 `-only-testing`，加上沒有快照的新開機模擬器，可以穩定重現這個問題。
- Swift 6 遞迴搜尋樹狀子節點時，若用 `children.lazy.compactMap(search).first`，成功分支可能在尋找索引和讀值時重算，成本會隨深度加倍。改用單次迴圈，依原順序找到第一個 match 就返回。

固定等待造成的偶發失敗見 [固定等待與大量輸出](xctest-fixed-waits.md)。
