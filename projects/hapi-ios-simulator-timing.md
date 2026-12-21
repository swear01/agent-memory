---
title: HAPI iOS 模擬器與 Xcode 計時陷阱
scope: projects/hapi-mobile-ci-benchmarks
project: hapi
status: active
created: 2026-12-11
updated: 2026-12-22
tags: [hapi, ci, xcode, ios, simulator]
---

iOS 計時時，先判斷慢段出現在模擬器開機、Xcode 首行，還是首個 suite 之前。通用的計時規則見 [HAPI mobile CI benchmark pitfalls](hapi-mobile-ci-benchmarks.md)。

## 測試結論要看 xcresult
- iOS 即使全綠也可能產生 `simctl_diagnostics`，而且發生在 `xcodebuild` 結束與 artifact upload 前。查原始 `.xcresult` 的 diagnosticsRef 與 hasCoverageData，不能只看測試 stdout。
- 實測 `-collect-test-diagnostics never` 會保留 testcase 狀態、`.xcresult` 和測試自行加的 PNG／JSON 附件，並移除 verbose simulator 蒐集。
- 若 stdout 被截斷，或平行 clone 改變 log 格式，用 `xcresulttool get test-results tests --path <bundle>` 比對完整 testcase 身分與結果。

## build-for-testing 與快取
- 在 ARM64 runner 上對 generic iOS simulator 做 build-for-testing，要明確限定 native ARCHS，避免白編 x86_64。
- Xcode 27.1 使用 custom Derived Data 時，Swift compiler log 的 CAS 路徑是該目錄內的 CompilationCache.noindex。用相容的 toolchain、image、架構、lockfile 區分快取，warm run 另確認實際 compiler cache hits。
- 分片改成原生架構的 build-for-testing 時，先核對原本 generic simulator build 的 CreateUniversalBinary。HAPI 在 Xcode 27.1 也編 x86_64。
- 要保持原驗證，可把通用建置放到 HapiKit 的 runner，檢查 lipo 輸出同時含 arm64 和 x86_64，並讓 app-build gate 依賴它。

## 開機與預置裝置
- 把 `simctl bootstatus -b` 放在開機計時起點，另記錄設定裝置、測試 invocation 到首個 suite。解包後才查 `already booted`，只得到開機耗時的上限。
- GitHub Xcode 27.1 image 上，預置和新建 iPhone 17 首次開機皆會執行 Data Migration。只有同 VM 同裝置第二次開機省掉 migration。
- 選預置裝置須比對 device type 與 runtime，不能以不同型號的開機 probe 代替正式測試。
- 要省模擬器首次開機的資料遷移（57–78 秒），可以把「開機過一次」的裝置目錄做成快取。做法是開機、靜置 60 秒、關機，再用 `cp -cR` 複製出來存檔；之後每輪用 `mv` 放回 `~/Library/Developer/CoreSimulator/Devices`。
- 放回的時機必須早於任何會啟動 CoreSimulatorService 的步驟，iPad 的 build-for-testing 也算在內。否則該台會顯示 `SIMULATOR created`，快照形同沒用。
- 實測開機從約 100 秒降到約 50 秒，整輪約省 35–40 秒。代價：Actions 快取按分支隔離，換 image 或換分支後的第一輪要重新播種，每台約多 4.5–5 分鐘。要讓 PR 用得到，播種得在 main 上做。
- 用 log 裡的 `SIMULATOR existing` 確認快照真的被用上，不要只看 restore 是否命中。

## 首行輸出與時序
- `bootstatus` 和測試跨 GitHub steps 時，分開看 ready、命令回顯、shell/env banner 和實際 invocation。合併 step 可去掉 shell 交接的分鐘級空檔，但第一條 Xcode stdout 和首個 suite 仍是兩個不同階段。
- 兩個 Xcode 版本的單一 `test` 命令都很快印出第一行，慢段改出現在編譯後到 suite。不能把第一行提早，當成裝置更快就緒。
- 首次 `xcodebuild` banner 遲到或 `simctl install` 慢時，保留 wall-clock marker，並以 sample 檔自己的採樣時間對照 banner。
- Xcode 27.1 hosted runner 上，早期 Xcode 取樣會讀取 DVT bundle。banner 前和首次 simctl install／launch 的堆疊，也會出現 CoreSimulator client 的 `SimProfilesPathMonitor` 和 device type profile 的 `CFBundle` 讀取。
- 預裝或先開 Settings 會提前 banner，但此對照的 device-ready 到首套件都更慢。比較整個前置區間，不能只看 Xcode 本身少等幾秒。
- 讓 Xcode 自己開機可以提早第一行輸出，但部分成本會移到最早需要系統鍵盤的 UI 測試。量到最後一個測試，並用 xcresult 內的 duration 找出移動的成本。
- 旁路 simctl 回覆 already booted，只代表查詢完成時已就緒。
- 遇到 `xcodebuild` 第一行輸出前的空白，先用 pty 確認不是緩衝造成，再用 `sample` 判斷它在等哪個服務。
- Xcode 首行很快、首個 suite 依然很慢時，用 `.xcresult` 的安裝、啟動請求、取得 PID、runnable、XCTest configuration 與 ready 等事件分段。若有 `com.apple.instruments.deviceservice.lockdown` 逾時，對齊它在 PID 到 runnable 的區間。

## 優先權與 CPU 排程
- GitHub hosted macOS（xcode-27）上，整棵 runner 程序樹（Runner.Worker → bash → xcodebuild）是 QoS 基準優先權 20，模擬器由 launchd 起的服務是 31–47。
- 開機尖峰時，xcodebuild 的外掛載入與 CoreSimulator 設定檔讀取全是 runnable，卻排不到 CPU（spindump 見 `throttle_lowpri_io`）。表現為 xcodebuild 第一行或「Beginning test session」前空等 1–4 分鐘。
- `nice`／`sudo nice -20`／`taskpolicy -t0 -l0`／`launchctl asuser|submit`／ProcessType=Standard 都仍是 20。
- 只有 ProcessType=Interactive 的 launchd 工作（`launchctl bootstrap gui/$(id -u)`）是 31。用 wrapper 包成 Interactive LaunchAgent 後，A/B 中位數為 8:32 對 10:03。
- wrapper 必須自己把輸出讀到 EOF 再退出。tail 也是 20，負載下落後近 50 秒會丟尾段。
- wrapper 要在背景執行再 `wait`，才能讓 cancel 的 SIGINT 進 trap。runner 在 SIGINT 後約 7.5 秒強制結束 step。
- 比較 nice 值前，先記錄實際 Xcode PID 的優先權，hosted runner 的初值可能已是 -10。
- 系統層 spindump 要寫 `sudo spindump <pid> 10 10 -noProcessingWhileSampling -o file`。不給 pid 時，第一個數字會被當成程序名稱（`Cannot find process with pid or partial name 10`）。
- 在 3 vCPU 滿載的 runner 上，每份 spindump 處理 6–7 分鐘且本身耗 CPU。若要取多個時間點，要並行或改日再取，且該輪牆鐘不能拿來比速度。

## 已排除的方向（xcode-27 image 20261123.0387.2）
- runner-images #14946 的 tvOS／watchOS 重複 runtime 循環確實存在，但和慢段沒有關聯。`simctl runtime delete --unusable` 能擋住複製；tvOS 即使刪除成功也會重新出現。
- 模擬器內的 diagnosticd 停不掉：runtime 裡沒有 killall，從主機 kill 後 launchd 會立刻重啟。
- `OS_ACTIVITY_MODE=disable` 會把 App 的 os_log 從 xcresult 裡清空，牆鐘差異落在雜訊內。
- 關掉 Spotlight 沒有收益。
