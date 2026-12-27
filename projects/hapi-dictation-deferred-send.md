---
title: HAPI composer：setText 後立刻送出會漏掉新文字（assistant-ui store 非同步）
scope: projects/hapi-dictation-deferred-send
project: hapi
status: active
updated: 2026-12-27
tags:
  - hapi
  - assistant-ui
  - composer
---

# 症狀

程式用 `api.composer().setText(...)` 插入文字（例如語音逐字稿），接著在 effect 裡送出，送出的訊息少了剛插入的文字。單元測試若把 assistant-ui 換成同步假物件，不會發現。

# 原因

- assistant-ui 的 tap store 晚於 React state 更新。同一段程式先 `setText` 再 `setStatus`，status 會先 render；`flushTapSync` 包住 `setText` 也沒有用。
- HAPI 的 `handleSend` 會先呼叫 `RichComposerInput.flushSerializedText()`，把編輯器 DOM 的舊內容寫回 store，蓋掉剛插入的文字。

# 做法

- 等 `useAuiState((s) => s.composer.text)` 真的 render 出預期文字，再觸發送出。
- 延後送出時，記下按下當時的草稿（文字、附件順序、排程、scratchlist、使用者編輯次數）。只有完全等於「當時草稿＋插入文字」才送，否則留在輸入框。逐項補條件會一直漏。

# 驗證

用真 `HappyComposer` 加 `useExternalStoreRuntime` 做暫時的 `web/e2e-fixtures` 頁面，以 Chromium 執行，參數 `--use-fake-ui-for-media-stream --use-fake-device-for-media-stream` 可模擬錄音。功能提示框會擋住 Playwright 點擊輸入框，看起來像輸入框被鎖住，改用 `focus()`。

# 相關：IME 與 ElevenLabs

- `RichComposerInput` 在組字（composition）期間不回報文字，外部改 `value` 會重建 DOM，打到一半的字就消失。要附加文字時，先保留到 `compositionend` 再接上。可用 CDP `Input.imeSetComposition` 在 Chromium 重現。
- ElevenLabs realtime 即使用 `CommitStrategy.MANUAL`，錄音過長時服務端也會自行 commit（官方文件寫約 36 秒）。不能把第一個 `committed_transcript` 當成錄音結束，要累加到自己呼叫 `commit()` 之後。
