---
title: Correct2026 考試 AI app：畫面只放答案
scope: projects/correct2026
status: verified
updated: 2026-12-22
tags: [Correct2026, ExamAI, UI, android, webview]
---

考試 app 的畫面只放答案，其他文字不可以擋住答案。遇到 WebView、APK、MIUI 或安裝問題時，看下面對應的段落。

## 畫面與回覆

- 答案頁只顯示答案與重點。不要顯示長篇規則原文、提示、說明或網路標籤。
- 學號參數只列算好的值。規則文字不顯示，只有出錯時才顯示一行短警告。
- 新增任何 UI 文字前先問：考試當下需要嗎？
- 答案看板沒有「我寫的」欄。錯誤答案用紅字；信心度用列底色（黃 = 中，紅 = 低）。
- 電腦版檢視器的欄位由上到下排，讓連續題目可以依序複製。試過由左到右的 masonry grid，已棄用。寬答案留在原欄，縮到最小 55%，再橫向捲動。
- 回覆使用者用中文，簡短，只講結果。使用者不想聽額外解釋（例如連線細節）。

## APK 與 WebView

- APK 裡 worker 不能從 `file:///android_asset` 載入。WebView 讀不到該路徑的 worker 腳本（fetch/XHR 也失敗），onerror 沒有訊息，頁面就顯示「沙盒錯誤」。
- 改用 Blob URL（見 `calcWorker` 函式原始碼）。頁面 CSP 需要 `worker-src blob:` 與 `'unsafe-eval'`。
- e2e 用 http 載入測不到這類問題。

## 真機除錯

- 本機有 SDK（`/opt/homebrew/share/android-commandlinetools`）與 `~/.android/correct2026-release.keystore`。密碼在 vault 項目「Correct2026-final-solution Android Keystore」。
- 暫時加 `WebView.setWebContentsDebuggingEnabled(true)` 自建，用同簽章的 `adb install -r -d`，資料不會丟。
- `adb forward tcp:9333 localabstract:webview_devtools_remote_<pid>` 後，用 Playwright `connectOverCDP` 在手機 WebView 內跑 JS。

## 儲存

- 答案不要存 localStorage。它約 5 MB 上限，滿了時 `setItem` 丟出的例外會被吞掉，重開 app 只剩舊快照，答案會「消失」。答案改存 IndexedDB `kv`。
- 使用者的姓名（考試姓名題用）只存在手機上（姓名欄，localStorage `eai_sname`），因為 repo 是公開的。不要放進程式碼。

## 網路

- MIUI 會在 app 切到背景時斷網，請求變成 Failed to fetch。作答中要開 dataSync 前景服務（KeepAlive）才保得住網路。

## 安裝新版

- 裝版會重啟 app，會中斷正在作答的工作。裝前先確認沒在作答：`adb forward tcp:8090 tcp:8080` 後 `curl /state`（loopback，不需熱點），看 jobs 有沒有 `run`。
- dbg 版的 VERSION_CODE 不要超過下一個 release，否則會出現 INSTALL_FAILED_VERSION_DOWNGRADE。

## Providers

- 手機上的 providers：claude-haiku-5-5、gpt-6-luna（gpt-6.1-luna 不存在）、gemini-4-hydrogen、OpenCode hy4-flash，全部啟用。
