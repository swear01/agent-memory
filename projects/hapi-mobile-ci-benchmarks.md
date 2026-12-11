---
title: HAPI mobile CI benchmark pitfalls
scope: projects/hapi-mobile-ci-benchmarks
project: hapi
status: active
created: 2026-12-11
updated: 2026-12-11
tags: [hapi, ci, github-actions, xcode, gradle]
---

- 用 attempt 和 job ID 固定比較對象。分開量 runner 等待、build、裝置就緒、實際 suite、Xcode 收尾和結果上傳。沒有 runner、沒有 steps 而被取消時，查 check annotations。沒有 `needs` 的 checks 可以同時等 runner。遇到 `The job was not acquired by Runner of type hosted even after multiple attempts`，不要把取消時間算成測試執行時間。[例](https://github.com/swear01/hapi/actions/runs/48852281829/job/150259867202)
- iOS 即使全綠也可能產生 `simctl_diagnostics`，而且發生在 `xcodebuild` 結束與 artifact upload 前。查原始 `.xcresult` 的 diagnosticsRef 與 hasCoverageData，不能只看測試 stdout。實測 `-collect-test-diagnostics never` 保留 testcase 狀態、`.xcresult` 和測試自行加的 PNG／JSON 附件，移除 verbose simulator 蒐集。若 stdout 被截斷或平行 clone 改變 log 格式，用 `xcresulttool get test-results tests --path <bundle>` 比對完整 testcase 身分與結果。[原慢輪](https://github.com/swear01/hapi/actions/runs/48852281829/job/150292182125) · [實測](https://github.com/swear01/hapi/actions/runs/48875802935)
- 在 ARM64 runner 上對 generic iOS simulator 做 build-for-testing，要明確限定 native ARCHS，避免白編 x86_64。Xcode 27.1 使用 custom Derived Data 時，Swift compiler log 的 CAS 路徑是該目錄內的 CompilationCache.noindex。用相容的 toolchain、image、架構、lockfile 區分快取，warm run 另確認實際 compiler cache hits。[實測](https://github.com/swear01/hapi/actions/runs/48846565639/attempts/2)
- Android workflow 有觸發不代表 Gradle test task 會重跑。外部 shared fixtures 需要宣告實際檔案內容為 task inputs。只改 fixture bytes 應重跑，清 project outputs 再用同輸入才應 FROM-CACHE。樣本的 JVM／instrumentation XML 依 job log 裡的 artifact ID 下載，在 rerun 前取證；同名 artifact 可能指向另一 attempt，舊 ID 也可能被清掉。[先前漏測](https://github.com/tiann/hapi/actions/runs/48763566740) · [fixture proof](https://github.com/swear01/hapi/actions/runs/48858438487/job/150242480291)
- Android emulator step 把 SDK 安裝、開機、Gradle 和測試混在一起。先抓第一個測試啟動、AVD 建立、SDK 各段與 Gradle profile；已有慢樣本單是 SDK／emulator／系統映像安裝就超過 10 分鐘。分片前後每個 API 都要確認合併 testcase 身分和狀態無遺漏、無重複，並比較總 runner 用量。完整 AVD snapshot cache 可能擠掉共用 Gradle 或 Xcode 快取，先查實際 repo cache limit。[SDK 慢輪](https://github.com/swear01/hapi/actions/runs/48864087948)
