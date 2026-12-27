---
title: "GitHub Actions 上的 Android：還原快取的舊測試結果、sdkmanager 卡住與 Gradle 快取膨脹"
scope: tools/gradle
status: active
updated: 2026-12-28
---

# GitHub Actions 上的 Android：舊測試結果、emulator 與 Gradle 快取

## 測試結果可能來自快取
- 從 `Cache hit for restore-key` 看實際來源 SHA，再核對各 task。還原快取得到的成功 XML，不能證明問題已修好。

## emulator
- 這一步混了 SDK 安裝、開機、Gradle 和測試，要分開計時。正常約為 SDK 40 秒、開機 40 秒、測試 40 秒；慢的時候 `sdkmanager` 會卡 3 分鐘，也見過安裝超過 10 分鐘。

## setup-gradle 快取
- 每個可寫入的 job 每次 push 都會另存一份約 165–290 MB 的 `gradle-transforms`，舊的不會清。統計用量時和 `gradle-home` 分開，並分開計算不同分支。
- 只讓一個 emulator 分片寫入，例如把 `cache-read-only` 設成 `matrix.api-level != 36 || matrix.shard != 0`。其他分片會經 restore key 讀到那一份。實測重跑速度不變，每次 push 的寫入從 7 份降到 3 份。
- 是否唯讀要逐 job 看還原與回存，不能從總用量反推。
- 建置失敗時 setup-gradle 仍可能存入部分輸出，先查首輪 XML。

## 縮短 PR 時間
- `assembleDebug` 和 `lintDebug` 放在同一個 4 vCPU job 會互搶。emulator 分片本來就會建 debug APK，拿掉重複的 assemble 後，lint 的 Gradle 時間從約 4:23 降到 3:08。
- OkHttp 的整通計時早於攔截器內的起點，150 ms 這類短 call timeout 的測試會因此偶發漏計。

私人細節：私人庫 `projects/hapi/mobile-ci-results.md`
