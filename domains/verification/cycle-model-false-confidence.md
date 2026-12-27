---
title: "RTL 模擬把 X 換成固定值才通過，不能當驗收"
scope: domains/verification
status: active
updated: 2026-12-28
tags: [architecture-model, X-propagation]
---

- **模擬時把 X 換成固定值只能除錯。** 驗收要用原廠 SRAM 模型、不換值；改 RTL 不去讀沒寫過的位址。

刺激不足的處理見 [先證明測試會失敗](prove-the-test-can-fail.md)。
