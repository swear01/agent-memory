---
title: "Android WebView APK：重開後資料變舊、真機上用 Playwright 除錯"
scope: tools/android
status: active
updated: 2026-12-28
---

# Android WebView APK：重開後資料變舊、真機除錯

- **重開 app 後資料只剩舊快照。** localStorage 約 5 MB，滿了時 `setItem` 丟例外，若被吞掉就像資料消失。大量資料存 IndexedDB。
- **切到背景後 `Failed to fetch`。** MIUI 會在背景斷網，進行中的請求要由 dataSync 前景服務保住。
- **真機除錯。** 暫時加 `WebView.setWebContentsDebuggingEnabled(true)`，用同簽章 `adb install -r -d`（資料保留），`adb forward tcp:9333 localabstract:webview_devtools_remote_<pid>`，再用 Playwright `connectOverCDP` 在 WebView 內跑 JS。安裝會重啟 app，先確認沒有進行中的工作。
- debug 版的 versionCode 不要超過下一個 release，否則之後正式版裝不上（`INSTALL_FAILED_VERSION_DOWNGRADE`）。
- worker 從 `file:///android_asset` 載入會失敗且 `onerror` 沒有訊息；改用 Blob URL，CSP 加 `worker-src blob:`（worker 內要 eval 時再加 `'unsafe-eval'`）。
