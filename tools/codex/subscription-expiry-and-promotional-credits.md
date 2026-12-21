---
title: ChatGPT 訂閱精確期限的查核方法
scope: tools/codex
status: active
updated: 2026-12-22
---

# 精確訂閱期限

郵件與 Stripe 帳務頁可能只顯示日期，甚至顯示不同日期。不要推定到期日午夜失效。

- 已登入的 ChatGPT 網頁會自然載入 `backend-api/subscriptions` 回應，可讀取 `active_until`、`entitlement.renews_at` 與 `scheduled_plan_change.plan_type`。兩個期限欄位的 UTC 時刻一致，可換算成所需時區。
- 查看方式：DevTools Network 篩選 `subscriptions`，看 Response／Preview。這是非公開介面的觀察方法，欄位與端點可能變動，每次以實際回應為準。
- 只查訂閱相關欄位，不搬移登入憑證，不保存付款 session 連結、帳號識別資料或完整網路紀錄。個人訂閱快照留在私有本機記憶與 QMD。
- 後台排定時間不等於已驗證實際切換。先前郵件日期應被較精確的當次帳號回應取代。

精確時間實作參考：https://bbs.kanxue.com/thread-291986.htm

過渡贈點與降級相關的查核，見同資料夾的「舊 Pro 降級與 62500 過渡贈點」筆記。
