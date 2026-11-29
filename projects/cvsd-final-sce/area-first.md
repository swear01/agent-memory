---
title: CVSD SCE 面積與 fit 排第一
scope: projects/cvsd-final-sce
status: verified
updated: 2026-11-30
---

使用者在 2026-11-30 判斷：主要問題是放不進去，clock／時序是次要的。面積與 fit 排第一優先，拍數線照跑。

規則：
- 任何改了 state 或 bits 的候選，驗收要附一個 ≤30 分鐘的面積數字（分模組快速合成加總，或經驗證的估算），不能只附 elab register 數。
- 完整 APR 之前，先做 ≤20 分鐘的 place 加 trial route fit 檢查。
- 合成連續兩次跑不完，就開根因票。
- die 同時評估加列和加寬。

起因：到 11/30 拍數已壓到約 85k，但這個架構沒有任何一份 mapped 面積。完整 DC 從來沒跑完過，疑似是 uniquify 爆量（compact63_write 3,476 份）加上 DW_div。
