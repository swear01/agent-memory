---
title: "座標零值正規化要有獨立測試"
scope: projects/hexapharma
status: active
updated: 2026-12-22
---

# 座標零值正規化要有獨立測試

向量 negate 與旋轉可能產生負零。部分相等性比較能區分正負零。先前的 property test 用同一組運算產生期望值，兩側一起產生負零，所以通過了。

- 若座標契約要求 canonical 正零，建立向量時一致地正規化。
- 用獨立的零向量，以及不同的旋轉、反轉組合檢查。
- 不要刪除零案例，也不要把 expected 改成跟錯誤實作相同。
- 正規化的修正未驗證。
