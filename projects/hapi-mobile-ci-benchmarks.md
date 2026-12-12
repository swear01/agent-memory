---
title: HAPI mobile CI benchmark pitfalls
scope: projects/hapi-mobile-ci-benchmarks
project: hapi
status: active
created: 2026-12-11
updated: 2026-12-12
tags: [hapi, ci, github-actions, xcode, gradle]
---

- 用 attempt 和 job ID 固定比較對象。分開量 runner 等待、build、裝置就緒、實際 suite、Xcode 收尾和結果上傳。沒有 runner、沒有 steps 而被取消時，查 check annotations。沒有 `needs` 的 checks 可以同時等 runner。遇到 `The job was not acquired by Runner of type hosted even after multiple attempts`，不要把取消時間算成測試執行時間。[例](https://github.com/swear01/hapi/actions/runs/48852281829/job/150259867202)
- iOS 即使全綠也可能產生 `simctl_diagnostics`，而且發生在 `xcodebuild` 結束與 artifact upload 前。查原始 `.xcresult` 的 diagnosticsRef 與 hasCoverageData，不能只看測試 stdout。實測 `-collect-test-diagnostics never` 保留 testcase 狀態、`.xcresult` 和測試自行加的 PNG／JSON 附件，移除 verbose simulator 蒐集。若 stdout 被截斷或平行 clone 改變 log 格式，用 `xcresulttool get test-results tests --path <bundle>` 比對完整 testcase 身分與結果。[原慢輪](https://github.com/swear01/hapi/actions/runs/48852281829/job/150292182125) · [實測](https://github.com/swear01/hapi/actions/runs/48875802935)
- 在 ARM64 runner 上對 generic iOS simulator 做 build-for-testing，要明確限定 native ARCHS，避免白編 x86_64。Xcode 27.1 使用 custom Derived Data 時，Swift compiler log 的 CAS 路徑是該目錄內的 CompilationCache.noindex。用相容的 toolchain、image、架構、lockfile 區分快取，warm run 另確認實際 compiler cache hits。[實測](https://github.com/swear01/hapi/actions/runs/48846565639/attempts/2)
- 把 `simctl bootstatus -b` 放在開機計時起點，另記錄設定裝置、測試 invocation 到首個 suite。解包後才查 `already booted` 只得到開機耗時的上限。GitHub Xcode 27.1 image 上，預置和新建 iPhone 17 首次開機皆執行 Data Migration，只有同 VM 同裝置第二次開機省掉 migration。選預置裝置須比對 device type 與 runtime，不能以不同型號的開機 probe 代替正式測試。[首次對照](https://github.com/swear01/hapi/actions/runs/48887175259) · [第二次開機對照](https://github.com/swear01/hapi/actions/runs/48888244118)
- `bootstatus` 和測試跨 GitHub steps 時，分開看 ready、命令回顯、shell/env banner、實際 invocation。合併 step 可去掉 shell 交接的分鐘級空檔，但第一條 Xcode stdout 和首個 suite 仍是兩個不同階段。兩個 Xcode 版本的單一 `test` 命令很快印出第一行，慢段改出現在編譯後到 suite，不能把第一行提早當成裝置更快就緒。[兩步暖跑](https://github.com/swear01/hapi/actions/runs/48900984896) · [單一命令 27.1](https://github.com/swear01/hapi/actions/runs/48902478226) · [單一命令 27.2](https://github.com/swear01/hapi/actions/runs/48904126944)
- 把產物 API lookup、傳輸、校驗與解包分開計時。舊版 `gh run download` 的慢樣本卡在 list-artifacts TLS handshake；新版按 upload output 的 artifact ID 直接 GET 並驗證 ZIP SHA-256 避開 lookup，但慢 runner 仍可能卡在 ZIP 校驗／解包。不能把整步時間歸因到壓縮包大小或 checksum。[原慢輪](https://github.com/swear01/hapi/actions/runs/48875802935/attempts/4) · [分段下載實測](https://github.com/swear01/hapi/actions/runs/48887268783)
- Android workflow 有觸發不代表 Gradle test task 會重跑。外部 shared fixtures 需要宣告實際檔案內容為 task inputs。只改 fixture bytes 應重跑，清 project outputs 再用同輸入才應 FROM-CACHE。樣本的 JVM／instrumentation XML 依 job log 裡的 artifact ID 下載，在 rerun 前取證；同名 artifact 可能指向另一 attempt，舊 ID 也可能被清掉。[先前漏測](https://github.com/tiann/hapi/actions/runs/48763566740) · [fixture proof](https://github.com/swear01/hapi/actions/runs/48858438487/job/150242480291)
- Android emulator step 把 SDK 安裝、開機、Gradle 和測試混在一起。先抓第一個測試啟動、AVD 建立、SDK 各段與 Gradle profile；已有慢樣本單是 SDK／emulator／系統映像安裝就超過 10 分鐘。分片前後每個 API 都要確認合併 testcase 身分和狀態無遺漏、無重複，並比較總 runner 用量。完整 AVD snapshot cache 可能擠掉共用 Gradle 或 Xcode 快取，先查實際 repo cache limit。[SDK 慢輪](https://github.com/swear01/hapi/actions/runs/48864087948)
