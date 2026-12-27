---
title: "Android 輸入法（IME）：不在「管理鍵盤」清單、面板跑版或圖示變黑、切不回上一個鍵盤、語音輸入怎麼接"
scope: tools/android
status: active
updated: 2026-12-28
tags: [android, ime, layout_gravity, tint, dark-mode, accessibility, recognize-speech]
---

裝好卻不在「管理鍵盤」清單：先查 service 有沒有 `android.view.InputMethod` 的 intent-filter（只有 `BIND_INPUT_METHOD` 權限和 `android.view.im` metadata 不夠），不要先懷疑 R8、廠商 ROM 或快取。

## 同一份 layout 在 Activity 正常，在面板卻壞掉

- **內容擠在左上角，圖示和背景圓環分離。** `FrameLayout` 不讀 `android:gravity`，也不報錯。子 view 設 `android:layout_gravity`，或改用 `LinearLayout`。
- **向量圖示維持黑色。** `app:tint` 由 AppCompat 的 inflater 處理；IME 用系統 inflater，會默默忽略。IME 的 layout 改用 `android:tint`（lint 抱怨就加 `tools:ignore`）或設 `imageTintList`；Activity 的保留 `app:tint`。
- **深色模式下設定頁黑底黑字。** 部分廠商系統會強制反轉。用 DayNight 主題、加 `values-night/`，並設 `android:forceDarkAllowed="false"`。
- **狀態一直停在「聆聽中」。** callback 從錄音執行緒改 view，`CalledFromWrongThreadException` 被 `runCatching` 吞掉。狀態 callback 一律 post 到主執行緒。
- **輸入完鍵盤消失，沒回到上一個鍵盤。** 先 `requestHideSelf` 再 `switchToPreviousInputMethod()`，且 `onFinishInputView` 又觸發一次。只觸發一次，並檢查後者的 Boolean 回傳值。

單元測試、lint、build 全綠，畫面仍可能是壞的。在模擬器啟用 IME、截圖，並用 `uiautomator dump` 核對座標。

## 語音輸入的三種接法

| 接法 | 怎麼啟動 | 在聊天泡泡之上 | 代價 |
|---|---|---|---|
| `ACTION_RECOGNIZE_SPEECH` Activity | 會送這個 intent 的鍵盤麥克風鍵（SwiftKey） | 否，會被泡泡整個蓋住 | 無 |
| 輸入法（`InputMethodService`） | 地球鍵或系統鍵盤選單 | 是（依文件與 AOSP，未實機驗證） | 要使用者啟用鍵盤 |
| 無障礙服務加浮動按鈕 | 自己的按鈕 | 是 | 銀行類 app 可能警告或拒用（網路說法，未實測） |

- 麥克風鍵的 intent 只會解析到 Activity，不能叫起另一個輸入法。兩條路要分開做。
- `switchToPreviousInputMethod()` 要 API 28+；26–27 用 `InputMethodManager.switchToLastInputMethod(token)`。
- `isAuxiliary` 和 `showInInputMethodPicker="false"` 會讓輸入法從地球鍵循環或選單消失。
- 打過字之後按地球鍵會先回到最近用過的輸入法，沒打字再按才依固定順序。
- 任何 app 都能用 `getEnabledAccessibilityServiceList()` 看到已啟用的無障礙服務，藏不掉。

錄音與斷句見 [語音輸入錄音](voice-endpointing-webrtc-vad.md)。
