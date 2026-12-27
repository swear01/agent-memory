---
title: "Codex／ChatGPT 桌面語音：Realtime voice connection failed 的查證，以及語音自訂指示放哪裡"
scope: tools/codex
status: active
updated: 2026-12-28
tags: [codex, chatgpt, voice, webrtc, custom-instructions]
---

一般 ChatGPT Voice、Codex 桌面 Voice、手機 Codex Remote Voice、Dot 通話和 dictation 聽寫是不同功能，設定不互通。

## 桌面語音中途斷線

症狀：macOS 桌面 App 成功建立通話後仍出現 `Realtime voice connection failed`（`source=webrtc`），失敗時間沒有規律。根因未確定。

- **先換網路試。** 曾有案例換網路後明顯改善，但同期 App 也重啟並換了 build。
- 記下**失敗當時的程序 build**，不要套用目前安裝的版本。
- `source=webrtc` 只能定位到傳輸層，不能判斷是本機還是遠端的問題。
- 改用手機 Codex Remote 未實測，且主機必須清醒、在線、桌面 App 開啟；`openai/codex#45541` 也回報 Remote Voice 中途斷線。

## 自訂指示的入口

「設定 → 個人化」有兩個不同入口：**編輯 ChatGPT 自訂指示**（帳號的對話偏好）和**編輯 Codex 自訂指示**。本機全域 `AGENTS.md` 又是另一個來源，改它不會更新 ChatGPT 帳號設定。

- 修改前等欄位載入完成；看到空白要重新載入確認，免得蓋掉原文。儲存後重新載入讀回。
- 簡短接話、允許重疊的偏好可以存進去，但語音是否照做沒有實測。

## 想從 App 內部覆寫語音 prompt（App 26.1002.52244 靜態檢查，新版要重驗）

- 語音的基礎 prompt 由遠端設定提供。該版以 `canUseLocalOverride: false` 呼叫，寫入 `realtime-voice-config-override` 沒有作用。
- 查到的 `silence_duration_ms: 500` 屬於聽寫，不是即時語音的設定。
- 助理說話時麥克風輸入仍持續傳送，不會自動靜音（只看程式結構，未現場測試）。
