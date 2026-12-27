---
title: ChatGPT Pro 的附贈點數與期限：每月 US$200 API 點數、62,500 過渡贈點、訂閱精確到期時間
scope: tools/codex
status: active
updated: 2026-12-28
tags: [codex, chatgpt, openai-api, credits, subscription]
---

API 點數（platform.openai.com）和 ChatGPT 內的 Work／Codex credits 是兩種東西，不能互用。

## 每月 US$200 API 點數

- **找不到領取處**：福利卡片標題是「Get $200 in API credits each month with Pro」。`chatgpt.com` 的設定頁沒看到，實際是在 `platform.openai.com` 的 Billing Overview 按 **Link & claim**，把 API 組織連到 ChatGPT 訂閱。兩個網站要分別登入。
- **代價（確認畫面明寫）**：領取後，該 API 組織的 API key 不能再用於 Codex，用自己買的點數付費也不行，要恢復就得取消這項福利。用 ChatGPT 訂閱登入的 Codex 和一般 API 呼叫不受影響。按下前先查有沒有 Codex 是用該組織的 API key 登入。
- **期限**：在帳單週期中途領取，首期只給剩餘期間的金額，到下一個帳單日到期。在 Billing 的 Credit grants 逐筆看金額與到期日。

## 舊 Pro $200 降級的 62,500 點過渡贈點（2026-12-31 到期）

- 收件者公開通知稱：Work／Codex 額度於 2026-10-30 從 Plus 的 20 倍改為 10 倍，附一次性 62,500 點。官方 Pro 文件只確認額度調低，沒有說明每個帳號的贈點資格。
- 官方換算 2,500 點＝US$100，所以名目使用價值是 US$2,500，不能兌現。先扣方案內含額度，再扣 credits。
- 社群轉述客服答覆：降級不撤回未用贈點，期限不變。降級後仍要讀回餘額確認。
- 來源：[Pro 說明](https://help.openai.com/en/articles/9793128-about-chatgpt-pro-tiers)、[點數規則](https://help.openai.com/en/articles/12642688-using-credits-for-flexible-usage-in-chatgpt-personal-plans)、[換算](https://learn.chatgpt.com/community/students)、[通知](https://www.reddit.com/r/OpenAI/comments/1wtlpx7/its_been_a_good_run/)、[客服轉述](https://www.reddit.com/r/ChatGPTPro/comments/1wvdhuu/has_anyone_kept_the_62500_promo_credits_after/)

## 訂閱精確到期時間

郵件與 Stripe 帳務頁可能只顯示日期，甚至互相不同，不要推定午夜失效。

- 在已登入的 ChatGPT 網頁開 DevTools Network，篩選 `subscriptions`，看 `backend-api/subscriptions` 回應的 `active_until`、`entitlement.renews_at`（UTC）與 `scheduled_plan_change.plan_type`。這是非公開介面，欄位可能變動。[參考實作](https://bbs.kanxue.com/thread-291986.htm)
- 只讀訂閱欄位，不保存登入憑證、付款 session 連結或完整網路紀錄。排定的切換時間不等於已切換。
