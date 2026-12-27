---
title: GitHub hosted runner 上 iOS 模擬器與 Xcode 的計時陷阱
scope: tools/xcode
status: active
updated: 2026-12-28
tags: [ci, github-actions, xcode, ios, simulator]
---

先判斷慢段在模擬器開機、Xcode 首行、首個 suite 之前，還是收尾。以下在 GitHub hosted macOS runner、Xcode 27.1 上量得。xcodebuild 排不到 CPU 見 [優先權與排程](github-hosted-xcodebuild-priority.md)。

## 哪些做法縮短了整輪

同一個專案從約 25 分鐘降到暖快取中位數 7:44，測試一項沒少。依序是：

1. 拿掉獨立的 simulator build；各 runner 用編譯快取自行建置，建完才開機。
2. 開過機的裝置快照，加上測完直接強制結束模擬器程序（收尾 53 → 37 秒，`.xcresult` 不變）。
3. Xcode 改成 Interactive 優先權。它會讓 App 原有的 SwiftUI 重繪迴圈更常卡死，要先修 App，見 [Swift 測試](../../domains/swift/xctest-xcresult-and-swiftui-pitfalls.md)。
4. iPhone 測試拆到兩台 runner 只省 1:13，總用量多 25–33%，因為每台都要付開機與 Xcode 啟動的成本。最後才考慮。

沒用的：預讀 plist／runtime；同一台 runner 上邊編譯邊開兩台模擬器，或用兩台模擬器分跑（更慢，還會啟動失敗）；把純邏輯測試搬出模擬器（只有幾秒）；關掉 Spotlight；`OS_ACTIVITY_MODE=disable`（會清空 xcresult 裡的 os_log）。

各輪差異可達一分鐘以上，要在同一 commit 交錯跑對照組。

## 建置與快取

- custom Derived Data 時，編譯快取在該目錄內的 CompilationCache.noindex。用 toolchain、image、架構、lockfile 區分快取，並確認實際 cache hits。

## 開機與裝置快照

- 首次開機會跑 Data Migration（57–78 秒），預置和新建裝置都一樣；同 VM 同裝置第二次才省掉。
- 快照做法：開機、靜置 60 秒、關機，用 `cp -cR` 複製裝置目錄存檔；之後每輪用 `mv` 放回 `~/Library/Developer/CoreSimulator/Devices`。整輪約省 35–40 秒。
- 放回必須早於任何會啟動 CoreSimulatorService 的步驟，build-for-testing 也算。log 出現 `SIMULATOR existing` 才是真的用上；`SIMULATOR created` 代表快照形同沒用。
- Actions 快取按分支隔離，要讓 PR 用得到，播種得在 main 上做。換 image 後第一輪每台多 4.5–5 分鐘。

## 量測

- `bootstatus -b` 放在開機計時起點，另記測試 invocation 到首個 suite。預裝或先開 Settings 會提前 banner，但到首套件更慢；比較整個區間，並量到最後一個測試。
- 第一行輸出前空白：先用 pty 確認不是緩衝，再用 `sample` 判斷在等哪個服務。首行快、首個 suite 慢：用 `.xcresult` 的安裝、啟動、PID、runnable、ready 事件分段。
- `-collect-test-diagnostics never` 會保留狀態和附件，並移除 `simctl_diagnostics` 蒐集。

## 不是測試問題的異常

- `Simulator device failed to launch <bundle id> … (SBMainWorkspace)` 或訊息含 `unknown to FrontBoard`：App 在測試開始前就沒啟動。很少見，重跑即可。
- `SimRenderServer` 在 App 安裝前可能衝到 3–5.8 GB 再自行回落。用量高的輪次也照常通過，不能拿它當逾時的原因，也不必加固定等待。
- 測試全過後 job 可能在 `Complete job` 停 2 分多鐘（平常約 21 秒），原因未確定。
