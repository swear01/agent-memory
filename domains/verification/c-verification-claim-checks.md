---
title: "Frama-C 31 WP 全部通過卻沒查未初始化，與迴圈端點 wrap 造成的錯誤 TRUE"
scope: domains/verification
status: active
updated: 2026-12-28
---

# C 程式驗證結果的採納條件

- **Frama-C/WP 全部通過但沒有初始化義務。** Frama-C 31 要顯式加 `-rte-initialized`，並核對原 C、所有函式與完整 obligation set。省略時得到的 TRUE 不能推到原 C。VLA／alloc 的 freshness、bounds、nonalias、lifetime 不能用 scalar nondet 初始化代替。
- **迴圈端點 `N-1` 在 INT_MIN wrap，造成錯誤的 TRUE。** 用大整數計算，確認 index、RHS、endpoint 都可表示，保留兩端的反例控制。
