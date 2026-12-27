---
title: 把上游錯誤內容寫進 log 前的金鑰遮蔽：容易漏的地方
scope: domains/software
status: active
updated: 2026-12-28
tags: [logging, secrets, redaction, proxy, gateway]
---

- 先用字面取代遮掉自己設定的金鑰，再截短。長的先換：較短的金鑰若是長金鑰的開頭，先換短的會留下後半段。
- 同時遮 JSON 跳脫後的形式。
- 樣式比對（處理不是自己設定的金鑰）放在截短之後，避免正規式掃超長內容。
- 自訂 header 可能放憑證（含 cookie、auth 類名稱）。一般 header 的值不要當成秘密，否則普通文字也會被遮掉。
- 樣式比對太寬會把 `token_not_supported` 這類錯誤碼也遮掉。測試要包含一個必須保持可讀的錯誤碼。
- 把上游的錯誤內容原樣回給用戶端，也會洩漏 gateway 自己的金鑰。
