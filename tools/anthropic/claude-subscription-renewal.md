---
title: Claude 訂閱何時到期？區分自動續訂、降級與取消
scope: tools/anthropic
status: active
updated: 2026-12-28
---

用訂閱帳號開啟 [Settings → Billing](https://claude.ai/settings/billing)，核對目前方案與下一期的完整說明。Claude Code 的 `subscriptionCreatedAt` 是訂閱建立時間，不能據此推算下次扣款日。

- 同時看到 `Your subscription will auto renew` 和 `Your downgrade … is scheduled for`，表示當天會改用較低方案續訂，不是停止扣款。回報日期、新方案與月繳或年繳。
- `Renew current Ultra plan` 是操作按鈕，不表示下一期仍是 Ultra。只查詢時不要按。付款卡旁的 `Expires` 是卡片效期。
- 預定變更不代表已生效。日期過後重新查看 Billing，確認實際方案。

私人細節：私人庫 `profile/subscriptions-and-api.md`。
