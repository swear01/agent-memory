---
title: "RTL 改寫的等價證據：內部訊號怎麼比、JasperGold SEC 的乘法器假反例與有界證明"
scope: domains/eda
status: active
updated: 2026-12-28
tags: [rtl, refactor, equivalence, ifdef, negative-control, jaspergold, sec, bbox_mul, miter]
---

適用情境：為了時序或面積改 RTL，拍數與輸出要完全不變，而且最後會用看不到的測資驗收。

## 新舊兩版並排比內部訊號時

- 只比輸出不夠：一個改寫的 307 組測試輸出全同，內部比較結果卻在 40 組中有 1,496 個邊緣不同。
- 未使用的暫存值可以不同，但要另外計數並列出。使用中，或致能是 X 時不同，一律算失敗。
- 對「不同但沒被用到」的值，用歸納證明「凡是可能被選用時，兩版的值相同」。證明要有負對照：故意拿掉一個寫入，工具必須找到反例。

## 用 JasperGold 證明兩版等價

- **手寫 miter 加一個大 invariant，只跑到有界深度。** 先查 invariant 漏了哪些暫存器的對應關係（讀取指標、請求計數、共用暫存器的部分位元）。後來改用 SEC app，其中一組版本的所有模式都得到無限證明。
- **SEC 報反例，但 RTL 模擬全對。** SEC 會自動把乘法器當黑盒，輸出可以是任意值，連不可能的進位都會出現。加 `-bbox_mul 64` 讓它用真的乘法器後，反例消失；代價是可能證不完。

前處理選項的取樣問題另見 [design compiler elaboration and run pitfalls](design-compiler-elaboration-and-run-pitfalls.md)；記憶體排程的改動見 [pipelined memory hazard verification](pipelined-memory-hazard-verification.md)；二值等價不涵蓋 X 行為，見 [gate level sdf sim debug](gate-level-sdf-sim-debug.md)。
