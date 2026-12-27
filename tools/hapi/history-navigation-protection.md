---
title: HAPI 跳到大綱或回覆的提問時，目標訊息被移除、導航被取消（history lease）
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, web, history, outline, navigation, streaming, trim, playwright]
---

# HAPI 的回覆導航與歷史保護

改 #1597 回覆導航與 #1542 串流 history protection 附近的程式時適用。

## 要保留的規則

三種狀態不同：跳到對話開頭只保留頭尾視窗；大綱與「跳到提問」必須保護中間的目標；導航結束後若仍在瀏覽歷史，保護不能立即消失。

- `setMessageViewMode('tail')` 的 navigation lease 檢查，必須先於同模式重設與 boundary release，否則接近底部的一格畫面會取消還在載入的導航。
- 只留最舊 600／最新 400 筆，會移除超過 1,000 筆時的中間目標。大綱與跳到提問共用 history-preserving lease。
- 釋放 lease 時，若仍是 history mode 且沒有 browsing boundary，要建立一個接續保護；回到 live tail 才解除。
- Lease 用計數，release 可重複呼叫，teardown 不得提前釋放其他導航的保護。
- 合併 queued message、agent-run event 或替換 reasoning snapshot 時，列數不一定增加。不能先移除 gap marker、只在超過上限時重建，否則缺頁卻沒有警告，回覆會配到錯的提問。重新 trim 時保留既有 gap。
- Start/end/cancel 由單一 navigation 物件管理，以 `signal.aborted` 判斷所有權。
- **關閉大綱後，晚到的回應又裝上 outline boundary。** 同一條載入路徑也給 tool-group hydration 用。套用當下重查大綱是否仍開著、這次請求是否為此而發（提案，未驗證）。
- 找不到回覆所屬的 prompt 時回 null，不往尾端猜。優先查 `buildAssistantReplyTargets`／`replyTargetsRef`，DOM 只當備援。Store 與 runtime 都用 `normalizeDecryptedMessage(m)?.role === 'user'` 並排除 failed。

## 捲動被取消

E2E 的 outline `viewport ratio 0`：約 4 萬 px 的 smooth scroll 被串流的 layout shift 取消，重試用光 4 秒期限。修法是 `scrollTargetIntoView` 距離超過 3 個 viewport 時用 `behavior:'instant'`。不是 `aside` 退場競態，加 `toHaveCount(0)` 反而每次失敗。

## 測試

- 用真實 store 與 HappyThread：載入 1,200 筆，從大綱和 response footer 選中間目標，且至少一筆串流寫入發生在 lease > 0 期間。另測「跳到開頭 → 選保留的尾端輸入 → lease=0 → 再寫入」，目標仍可見。
- `HappyChatContextValue` 新增的導航欄位要設為可選（`?:`），否則 8 個以上無關的元件測試都得補 mock。
- Playwright webServer 60 秒逾時時，先手動啟動 `bun run --cwd web dev -- --port 5179 --strictPort`。
