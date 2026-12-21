---
title: HAPI Android 與 Gradle CI 計時陷阱
scope: projects/hapi-mobile-ci-benchmarks
project: hapi
status: active
created: 2026-12-11
updated: 2026-12-22
tags: [hapi, ci, github-actions, gradle, android]
---

Android workflow 的計時與快取問題。通用的計時規則見 [HAPI mobile CI benchmark pitfalls](hapi-mobile-ci-benchmarks.md)。

## Gradle 測試是否重跑
- Android workflow 有觸發，不代表 Gradle test task 會重跑。
- 外部 shared fixtures 需要宣告實際檔案內容為 task inputs。只改 fixture bytes 應重跑；清掉 project outputs 後，用同樣的輸入才應 FROM-CACHE。
- 樣本的 JVM／instrumentation XML 依 job log 裡的 artifact ID 下載，要在 rerun 前取證。同名 artifact 可能指向另一 attempt，舊 ID 也可能被清掉。

## emulator 步驟與分片
- Android emulator step 把 SDK 安裝、開機、Gradle 和測試混在一起。先抓第一個測試啟動、AVD 建立、SDK 各段與 Gradle profile。
- 已有慢樣本，光是 SDK／emulator／系統映像安裝就超過 10 分鐘。
- 分片前後，每個 API 都要確認合併後的 testcase 身分和狀態無遺漏、無重複，並比較總 runner 用量。
- 完整 AVD snapshot cache 可能擠掉共用的 Gradle 或 Xcode 快取。先查實際 repo cache limit。

## setup-gradle 快取
- 多台 Android runner 造成快取擠壓時，從每個 setup-gradle 的 Saved/Restored cache entry 找出實際的鍵與分支，對回 Actions 快取清單的 ID 和大小。
- 除 gradle-home 外，要分別統計 gradle-transforms 等分層項目。名稱相同但分支不同的項目要分開計算。
- 驗證唯讀效果時，逐 job 檢查還原與回存。不能從總用量反推是否污染。
- setup-gradle 的每個寫入 job，每次 push 都另存一份約 165–290 MB 的 gradle-transforms，舊的不會清。
- 只讓一個 emulator 分片寫入時（`matrix.api-level != 36 || matrix.shard != 0` 設為唯讀），其餘分片會透過 job 層級的 restore key 讀到那一份。重跑速度不變，每次 push 的寫入從 7 份降到 3 份。
- 把 main 上 last_accessed 早於最新 run 開始時間的 gradle-* 項目刪掉。upstream 估計可釋放 7.2 GB。
- Gradle 快取建立失敗時，先查首輪的 XML。setup-gradle 仍可能寫入部分成功的輸出。
- 從 Cache hit for restore-key 看實際來源 SHA，再核對各 task 的 FROM-CACHE。相同輸入下失敗過的 core:data 可能每輪重跑。
- HubEndpointRouterTest 的 150 ms 呼叫逾時，在停用快取時也能漏計，因為 OkHttp 的整通計時早於攔截器內的起點。
- 不能用還原快取得到的成功 XML，判定該問題已修復。

## PR 關鍵路徑
- Android PR 的關鍵路徑原本是 apk-lint：`:app:assembleDebug` 和 `lintDebug` 搶 4 vCPU。各 emulator 分片本來就會建 debug APK，所以拿掉重複的 assemble 後，lint job 的 Gradle 時間從約 4:23 降到約 3:08，PR 牆鐘中位數從 4:49 降到 4:13。之後關鍵路徑換成 API 36 分片和 JVM job。
- 重跑的關鍵路徑是 emulator 分片：SDK 安裝約 40 秒（emulator 套件加 system image，偶爾 sdkmanager 卡 3 分鐘）、開機約 40 秒、測試約 40 秒。
- 不能開 PR 時，可以在 push 觸發條件加 commit 訊息標記（例如 `[pr-sim]`），讓這種 commit 走唯讀快取並預抓 Robolectric。種子 commit 的訊息本身不能含這個字串。
