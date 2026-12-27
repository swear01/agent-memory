---
title: "購物網站對 agent 的可用性（Amazon、Shopee、露天、酷澎、淘寶）與報價核對"
scope: tools/browser
status: active
updated: 2026-12-28
tags: [shopping, price, amazon, shopee, taobao, adb, coupang]
---

# 購物網站對 agent 的可用性

2026-11 實測（Claude 桌面 app 內建瀏覽器 + Android adb）。

- **搜尋結果摘要的價格不是現價。** 曾把摘要的 368 元排成最便宜，打開商品頁是 468 元，排名整個反過來。沒打開核對的價格要標明。
- 比價網（FindPrice、飛比）的列表可能沒寫件數，先確認一箱幾瓶再換算單價。

## 各網站

- **Amazon**（.com / .co.jp / .fr）：擋 AI agent，頁面拒絕載入。不要重試，改用 WebSearch 摘要或第三方比價頁。
- **Shopee 台灣**：內建瀏覽器開搜尋頁會出現流量驗證頁。不要嘗試繞過，請使用者自己查。
- **露天（Ruten）**：冷門型號常回傳不相關商品，不可當作「沒有販售」的證據。
- **酷澎**：內建瀏覽器打得開商品頁。切換容量、數量時網址不變，給連結時要寫明該選哪些選項。

## 淘寶 App（adb）

- 用 App 比網頁穩。搜尋可直接開 deep link：
  `adb shell am start -a android.intent.action.VIEW -d 'taobao://s.taobao.com/search?q=<URL-encoded 關鍵字>'`
- **連續搜尋、滑動和點擊會跳驗證碼，再把帳號登出**（一個 session 內三次）。每次只搜一個詞、最多滑一次後就沒再發生。型號與評價先用網路查，淘寶只用來看價格和加購物車。驗證碼交給使用者。
- **搜尋頁的價格是最便宜規格的價格。** 三次都錯（例如「USB 麥克風」列 ¥22.9 是 3.5 mm 版，USB 版 ¥49.9）。沒看到所需規格的價格就寫「起價，規格未確認」。規格選單優先請使用者點或傳截圖。
- 「¥99 免運」不代表大件也免運（查到的限制是 10 kg、三邊和 150 cm 以下），以結帳頁顯示的運費為準。結帳、付款由使用者自己做。
