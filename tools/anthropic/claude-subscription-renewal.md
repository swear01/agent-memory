---
title: Claude 訂閱何時到期？區分自動續訂、降級與取消
scope: tools/anthropic
status: active
updated: 2026-12-29
---

用訂閱帳號開啟 [Settings → Billing](https://claude.ai/settings/billing)，核對目前方案與下一期的完整說明。Claude Code 的 `subscriptionCreatedAt` 是訂閱建立時間，不能據此推算下次扣款日。

- 同時看到 `Your subscription will auto renew` 和 `Your downgrade … is scheduled for`，表示當天會改用較低方案續訂，不是停止扣款。回報日期、新方案與月繳或年繳。
- `Renew current Ultra plan` 是操作按鈕，不表示下一期仍是 Ultra。只查詢時不要按。付款卡旁的 `Expires` 是卡片效期。
- 要確認精確時間，在允許查看網路請求的瀏覽器開啟開發者工具 → Network，重新載入 Billing，唯讀查看頁面載入的 `subscription_details` 回應。以 `scheduled_downgrade.date` 為降級排程，另核對 `next_charge_at`（下次扣款）。將帶 Z 的 UTC 時間轉成使用者時區，注意跨日。缺少降級時間時，不用扣款日期或午夜代推；不要保存完整回應。
- 預定變更不代表已生效。日期過後重新查看 Billing，確認實際方案。

私人細節：私人庫 `profile/subscriptions-and-api.md`。
