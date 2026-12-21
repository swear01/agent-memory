---
title: "Library API 修通後仍須檢查結果退化"
scope: "tools/python"
status: active
updated: 2026-12-21
---

# Library API 修通後仍須檢查結果退化

歷史執行先因 AffinityPropagation 物件沒有 converged_ 屬性而退出；修改後，同一小型案例雖產出 CSV，評分卻是 0.833333，低於要求的 1.0。

採用 library 屬性前，核對已安裝版本的實際介面。排除 AttributeError 只證明程式走得更遠，不能取代原本的品質門檻；以相同資料與評分檢查新方法，退化時保留已驗證的基線或明示差異。

曾提議的 convergence 替代判斷不在本筆記中視為已驗證 API。
