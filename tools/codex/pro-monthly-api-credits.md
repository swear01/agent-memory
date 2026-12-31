---
title: ChatGPT Pro 的附贈點數與 API 組織管理：每月 API 點數、62,500 過渡贈點、CORS 排查與移除舊組織
scope: tools/codex
status: active
updated: 2026-12-31
tags: [codex, chatgpt, openai-api, credits, subscription]
---

API 點數（platform.openai.com）和 ChatGPT 內的 Work／Codex credits 是兩種東西，不能互用。

## 每月 API 點數（Pro $100／$200／$500）

- **資格與 1 對 1 限制**：適用於付費 ChatGPT Pro（$100／$200／$500）與符合資格的 Business 方案（Plus、免費試用、Enterprise、Edu 不符）。帳號必須是目標 API 組織的 **Owner**（Member／Reader／一般 Admin 不行），且兩邊須為**同一個 Email**。嚴格 **1 對 1**：一個 ChatGPT 訂閱只能連結一個 API 組織，一個 API 組織也只能接受一個訂閱連結。官方規定合格付費訂閱須生效滿 **7 天**才能領取；變更方案若在金流端產生新訂閱週期，7 天會重算。
- **找不到領取處與降級／改綁**：福利卡片可能在 `platform.openai.com` Billing Overview（**Link & claim**）或 `chatgpt.com` **Settings → Billing**（兩個網站須分別登入）。降級回不符資格方案（如 Plus）時，原組織連結會在該期結束時自動移除，之後重升不會自動綁回舊組織；若要在 Pro 續訂期間改綁，須在下次續訂前 **Cancel benefit / Unlink**（會立刻收回當期未用完的贈送額度，自購點數不受影響），等續訂後再重新領取。
- **真實資格排查（避開 `platform.openai.com` CORS）**：在 `platform.openai.com` Billing Overview 背景查詢 `chatgpt.com/backend-api/product-account-links/accounts/<id>/benefits/chatgpt_api_credits_promo?destination_type=api_org` 可能出現 `net::ERR_FAILED (CORS: MissingAllowOriginHeader)` 而隱藏提示（同一頁的 `.../organizations/<org_id>` 跨網域查詢可正常回 HTTP 200 與 `{"link": ..., "can_link": ...}`）。排查時改看 `chatgpt.com/settings/billing` 同網域的認證回應：
  - `.../benefits/chatgpt_api_credits_promo?destination_type=api_org`（`eligible`、`ineligibility_reason: "not_qualified"`）
  - `.../accounts/<id>?destination_types=api_org`（`links` 陣列，確認目前綁定）
  - `.../product-account-links/discovery?...&destination_type=api_org`（`destinations`，列出你擔任 Owner 的可選組織）
- **代價（確認畫面明寫）**：領取後，該 API 組織的 API key 不能再用於 Codex，用自己買的點數付費也不行，要恢復就得取消這項福利。用 ChatGPT 訂閱登入的 Codex 和一般 API 呼叫不受影響。按下前先查有沒有 Codex 是用該組織的 API key 登入。
- **期限**：在帳單週期中途領取，首期只給剩餘期間的金額，到下一個帳單日到期，未用完不累計。在 Billing 的 Credit grants 逐筆看金額與到期日。

## 移除未使用的單一 Owner API 組織

- `platform.openai.com` 沒有自助「刪除組織」按鈕，**OpenAI 人工客服也無法協助停用或移除單一 Owner 的 API 組織**（即使 Free tier、餘額 $0.00、從未使用；實測客服回覆每個有效 API 組織都必須至少有一位 Owner，未轉移所有權前不能移除）。
- 正確做法：到 `platform.openai.com/settings/profile/user` 把 **Default organization** 改成仍在使用的組織，舊組織直接放著不用即可（若只是不想看到舊名字，可在 **Settings → Organization → General** 改名）。**切勿**點帳號設定裡的 **Delete account**。

## 舊 Pro $200 降級的 62,500 點過渡贈點（2026-12-31 到期）

- 收件者公開通知稱：Work／Codex 額度於 2026-10-30 從 Plus 的 20 倍改為 10 倍，附一次性 62,500 點。官方 Pro 文件只確認額度調低，沒有說明每個帳號的贈點資格。
- 官方換算 2,500 點＝US$100，所以名目使用價值是 US$2,500，不能兌現。先扣方案內含額度，再扣 credits。
- 社群轉述客服答覆：降級不撤回未用贈點，期限不變。降級後仍要讀回餘額確認。
- 來源：[Pro 說明](https://help.openai.com/en/articles/9793128-about-chatgpt-pro-tiers)、[點數規則](https://help.openai.com/en/articles/12642688-using-credits-for-flexible-usage-in-chatgpt-personal-plans)、[換算](https://learn.chatgpt.com/community/students)、[通知](https://www.reddit.com/r/OpenAI/comments/1wtlpx7/its_been_a_good_run/)、[客服轉述](https://www.reddit.com/r/ChatGPTPro/comments/1wvdhuu/has_anyone_kept_the_62500_promo_credits_after/)

## 訂閱精確到期時間

郵件與 Stripe 帳務頁可能只顯示日期，甚至互相不同，不要推定午夜失效。

- 在已登入的 ChatGPT 網頁開 DevTools Network，篩選 `subscriptions`，看 `backend-api/subscriptions` 回應的 `active_until`、`entitlement.renews_at`（UTC）與 `scheduled_plan_change.plan_type`。這是非公開介面，欄位可能變動。[參考實作](https://bbs.kanxue.com/thread-291986.htm)
- 只讀訂閱欄位，不保存登入憑證、付款 session 連結或完整網路紀錄。排定的切換時間不等於已切換。
