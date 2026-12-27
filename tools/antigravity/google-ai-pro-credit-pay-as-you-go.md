---
title: Antigravity 在個人訂閱與 Google Cloud 計費間切換；用 Google AI Pro 每月 US$10 抵免額與自費風險
scope: tools/antigravity
status: active
updated: 2026-12-28
tags: [antigravity, google-ai-pro, cloud-billing, credits, pay-as-you-go, vertex-ai, agy-auth]
---

Google AI Pro 每月送的 US$10 是 Google Cloud 抵免額，不會補進 Antigravity 的訂閱額度，要走另一個計費入口。2026-12 在桌面 App 實測可用。

## 設定

1. 在 Google Developer Program 把抵免額領到 Cloud Billing 帳戶。每筆自發放日起一年有效，沒用完會累積。
2. 開一個獨立的 Cloud 專案，連到該帳單帳戶，啟用 Agent Platform API（`aiplatform.googleapis.com`），設好支出上限。
3. Antigravity 登入選 **Use Business Account → Continue with Google Cloud → Pay As You Go**，填 Project ID，區域選 `Global`。個人 Gmail 可用。
4. 這個模式每次請求都計費，不會「訂閱用完才切換」。要用回訂閱額度就切回個人登入。

AI Studio 的 API key 是另一條路。帳戶若為 Prepay，要先有正的預付餘額，看得到抵免額也可能回 402。

## 切換帳號

App 與 `agy` CLI 共用同一份登入，不能一邊用訂閱、另一邊用 Cloud 專案。`agy login --status` 顯示目前是哪一種。

官方做法是登出再登入。第三方工具 `@fikrilal/agy-auth`（當時 0.5.3）可保存多組登入，但會讀寫 Keychain 裡的 OAuth 憑證，安裝前要先接受這個風險：

```
agy-auth add --alias gcp --gcp --project <project-id> --region global
agy-auth login --alias sub --relaunch
agy-auth switch <alias> --relaunch
agy-auth list
agy-auth usage
```

App 會快取憑證，切換後必須重啟，所以要加 `--relaunch`。切換前先確認 App 裡沒有進行中的工作。

切到商務登入後，桌面 App 的麥克風變成「Record voice memo」，不再即時轉文字（推測與登入模式有關）。可改用系統聽寫。

## 費用一直漲、抵免卻是 0

- 不代表正在自費：即時費用是抵免前的估算，實際費用與抵免通常約一天後才結算，這段期間抵免額餘額不會動。之後在帳單報表選該專案、開啟促銷抵免，看淨額。實測結算後約 99.9% 被抵掉。

## 不能保證零自費

- 沒找到「只用抵免額，用完就停」的開關。
- 支出上限按**抵免前**的毛費用觸發，而且有延遲，超出的部分照常計費。
- 要停止新增費用，就停用該專案的 Agent Platform API。已送出的請求仍會結算。
私人細節：私人庫 `tools/antigravity/fleet-and-preferences.md`；用 `qmd.sh --private` 搜尋「Google Cloud 費用上限 抵免額」
