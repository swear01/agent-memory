---
title: Correct2026 考試 AI app：畫面只放答案
scope: projects/correct2026
status: verified
updated: 2026-12-14
tags: [Correct2026, ExamAI, UI, android, webview]
---

- **答案頁只顯示重點（答案）。** 使用者明確要求：不要長篇規則原文、提示、說明、網路標籤之類擋住答案；學號參數只列算好的值，規則文字不顯示，只有出錯才顯示一行短警告。新增任何 UI 文字前先問「考試當下需要嗎」。
- **回報也要短。** 使用者不想聽額外解釋（例如連線細節），只講結果。
- **APK 裡 worker 不能從 file:///android_asset 載入。** WebView 讀不到該路徑的 worker 腳本（fetch/XHR 也失敗），onerror 無訊息→「沙盒錯誤」。改用 Blob URL（`calcWorker` 函式原始碼），頁面 CSP 需 `worker-src blob:` 與 `'unsafe-eval'`。e2e 用 http 載入測不到這類問題。
- **真機除錯法。** 本機有 SDK（/opt/homebrew/share/android-commandlinetools）與 `~/.android/correct2026-release.keystore`（密碼 vault 項目「Correct2026-final-solution Android Keystore」）；暫時加 `WebView.setWebContentsDebuggingEnabled(true)` 自建、同簽章 `adb install -r -d` 不丟資料，`adb forward tcp:9333 localabstract:webview_devtools_remote_<pid>` 後用 Playwright `connectOverCDP` 在手機 WebView 內跑 JS。
- **答案別存 localStorage。** 約 5 MB 上限，滿了 `setItem` 丟例外被吞掉，重開 app 只剩舊快照（答案「消失」）。答案已改存 IndexedDB `kv`。
- **MIUI 背景斷網。** app 切到背景，請求就變成 Failed to fetch；作答中開 dataSync 前景服務（KeepAlive）才保得住網路。
- **裝新版前先確認沒在作答。** 裝版會重啟 app，中斷正在作答的工作。`adb forward tcp:8090 tcp:8080` 後 `curl /state`（loopback 免熱點）看 jobs 有沒有 `run`。dbg 版的 VERSION_CODE 不要超過下一個 release，否則會 INSTALL_FAILED_VERSION_DOWNGRADE。

- The user's name (for exam name questions) is stored only on the phone (the 姓名 field, localStorage `eai_sname`) because the repo is public; never put it in the code.
- Answer board: no "我寫的" column. Wrong answers show in red text; confidence shows as the row tint (yellow = medium, red = low).
- Phone providers (2026-12-14): claude-haiku-5-5, gpt-6-luna (gpt-6.1-luna doesn't exist), gemini-4-hydrogen, OpenCode hy4-flash, all enabled.
- Computer viewer: columns read top to bottom so consecutive questions can be copied in order. A left-to-right masonry grid was tried and rejected. A wide answer stays in its column, shrunk to as small as 55%, then scrolls sideways.
- Reply to the user in Chinese, briefly.
