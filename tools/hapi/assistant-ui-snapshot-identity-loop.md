---
title: "assistant-ui useSyncExternalStore 快取失效與 caret 依賴漂移死循環"
scope: tools/hapi
status: active
updated: 2026-12-22
---

# assistant-ui useSyncExternalStore 快取失效與 caret 依賴漂移死循環

## 現象與錯誤

在 HAPI Web 對話介面（特別是長對話歷史冷加載後）向上滑動時，畫面立即白屏崩潰並顯示 Error Boundary：
`Maximum update depth exceeded. The result of getSnapshot should be cached to avoid an infinite loop.`（Production Minified React error #185）。

## 根本原因

此錯誤由套件底層的引用不穩定與依賴版本漂移共同造成：

1. React 18 的 `useSyncExternalStore` 要求外部狀態未變時，`getSnapshot()` 回傳同一個引用（`Object.is(inst.value, getSnapshot()) === true`）。否則 React 判定狀態一直在變，陷入渲染無窮迴圈（超過 50 次渲染上限）。
2. `@assistant-ui/core@0.2.23` 的訂閱與快取有缺陷：
   - `ThreadListRuntimeImpl.subscribe(callback)` 綁定到 `this._core.subscribe(callback)`，而不是內部的 `this._stateBinding.subscribe(callback)`。
   - 因此負責快取的 `LazyMemoizeSubject` 沒有活躍訂閱者（`isConnected === false`）。未連接時，每次 `LazyMemoizeSubject.getState()` 都會建立新的 `{ mainThreadId: ... }` 物件字面量，引用每次都不同。
3. Caret 依賴漂移：`@assistant-ui/react@0.14.29` 宣告 `"@assistant-ui/tap": "^0.9.6"`。重新安裝或更新 lockfile 時，tap 可能升到 `tap@0.9.18`（`>= 0.9.14`）。該版本啟用嚴格的 snapshot 一致性防護，會攔截未快取的 snapshot 並拋出崩潰。
4. 觸發條件：上游把冷啟動訊息載入量縮到 20 則。使用者稍微滑動就會觸發頂部 coverage 動態載入，驅動 `SessionChat` / `useExternalStoreRuntime` 頻繁呼叫 `setAdapter`，進而引爆死循環。

## 解決方案

用 `pnpm patch` 對 `@assistant-ui/core`（0.2.23）建立持久化補丁：

1. 將 `ThreadListRuntimeImpl.subscribe` 改為訂閱 `this._stateBinding`。
2. 在 `LazyMemoizeSubject.getState()` 加入 `shallowEqual` 淺比較快取，使未連接狀態下連續讀取時，資料未變就回傳同一個物件引用。

## 驗證原則

靜態 mock 單元測試抓不到這類引用死循環。必須用瀏覽器真實 DOM 捲動，或 end-to-end 測試（例如 Playwright 在實際長對話中連續快速捲動），確認 0 page errors。
