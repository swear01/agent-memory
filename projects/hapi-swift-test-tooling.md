---
title: HAPI Swift 測試工具與 app 效能陷阱
scope: projects/hapi-mobile-ci-benchmarks
project: hapi
status: active
created: 2026-12-11
updated: 2026-12-22
tags: [hapi, swift, xctest, swift-testing, performance]
---

Swift 測試與 app 效能的問題。Xcode 計時與模擬器開機見 [iOS 模擬器與 Xcode 計時](hapi-ios-simulator-timing.md)。

## 核對 Swift Testing 結果
- 用 Swift Testing 的主控台比對 HapiKit 時，即使 `tee` 的原始文字，也可能缺少單一測試的通過行。
- 使用 `swift test --xunit-output` 保留 xUnit、原始文字與管線退出狀態。
- 用 XML 的類別和方法配對 Swift Testing；用文字另外核對 XCTest、參數化案例數與套件級結果。
- 顯示名稱可能不同或重複，不應只比對總數。

## XCTest 分片
- XCTest 分片可用一份 `-only-testing` 類別清單，加上它的 `-skip-testing` 補集，讓新增的類別繼續執行。
- 用兩份 `.xcresult` 比對基準的 testcase 身分與各自結果，檢查交集、聯集和原有附件。

## 重複執行與逾時
- Xcode 27.1 使用 `-test-iterations` 重複 XCTest 時，先核對每個方法的執行次序和原定跳過。
- 實測 XCTest 會把同一方法跑完才換下一項。遇到原有的 runtime skip 只記一次。
- `.xcresult` 根節點的 testsCount 按方法去重，逐次結果要查測試明細及 App PID。
- 確認每個可執行方法完整跑足、跳過清單一致，且任何一次失敗仍會回傳失敗。不能把同一 PID 的重複觀測當成獨立啟動。
- Xcode 27.1 顯示 exceeded execution time allowance 後又印出 passed，甚至重啟 App 跑完後續案例時，先讀原始 `.xcresult` 的每項結果、測試識別與跳過。
- 以不同 PID 分開計次。整段時間從最早 suite 開始，量到最後一次結束，另外列出重啟間隔。
- 用 App 送出的事件、Xcode 接收時間與系統堆疊的實際取樣區間作交叉檢查。逾時後的堆疊可能已在別的測試裡。
- 勿從遲到的通過訊息覆蓋失敗。
- 定位模擬器間歇掉焦時，把 app 的 PID 與日誌內嵌時間，對齊 `.xcresult` 中 XCTRunnerIDESession 的測試起訖。
- 不要用 GitHub 收件時間歸因，也不要把沒有標明服務的 XPC 中斷，當成已知是鍵盤失效。
- 比較前先按測試檔案版本、原生聚焦或 interactor、觀察時窗分組。

## Swift 效能與 SwiftUI 重繪
- 改成 Interactive 優先權後，若某個 UI 測試從 10 多秒變成 40–200 秒以上，先懷疑 App 本身的 SwiftUI 重繪迴圈，再懷疑 CI。
- HAPI 的例子：sheet 內的 NavigationStack 用 `navigationDestination(isPresented:)` 推入。在同一個程序第一次推入、而且剛開機的模擬器還很忙時，SwiftUI 每一幀都重算被推入的頁面（每秒 120–1000 次，`_printChanges` 顯示 `@self changed`），主執行緒滿載。
- 改用 `NavigationStack(path:)` 加 `navigationDestination(for:)`，並用固定的標記值，不要用每項工具的 id。否則切到相鄰項目時會再推一層。
- 內容、toolbar、safeAreaInset、動畫、equatable、延遲推入都不是原因。
- 主機上的 lldb 連不進模擬器裡的 App（`attach failed: no such process`，加 sudo 也一樣）。所以改在 App 內計數重算次數，超過門檻時印出 `Thread.callStackSymbols`。
- 用 Interactive 搭配 `-only-testing`，加上沒有快照的新開機模擬器，可以穩定重現這個問題。
- Swift 6 遞迴搜尋樹狀子節點時，若用 `children.lazy.compactMap(search).first`，成功分支可能在尋找索引和讀值時重算，成本會隨深度加倍。改用單次迴圈，依原順序找到第一個 match 就返回。
- 用多個符合值、隱藏子樹、無匹配及深層單一路徑核對物件身分與呼叫次數。Xcode 27.1 的 Debug 與最佳化組態都能重現。
- Swift AsyncStream 的 yield 與接收側完成寫入是兩個事件。SSE 測試需要驗證消費者收到的資料時，同時等待游標和收件條件。
- 停止後等 idle，再檢查順序、內容與重複收件。用故意延遲最後一筆和注入額外一筆作正反驗證，保留原本的時限與斷言。
