---
title: ABC 用 double 放大 EPFL AIG 測資前先轉 SOP logic
scope: projects/aig-gpu
status: active
updated: 2026-12-02
tags: [AIG, ABC, EPFL, benchmark]
---

需要放大 EPFL 電路來測 AIG rewrite 平行化時，ABC 的 `double` 要讀 SOP logic。從 `strash` 直接接 `double` 會被拒絕，需先跑 `logic`，複製後再 `strash` 以輸出 AIGER。

```sh
abc -q 'read input.aig; strash; logic; double; strash; print_stats; write_aiger doubled.aig'
```

兩次 `double` 可連著跑得到四倍圖。用 `print_stats` 確認 PI、PO 與 AND 數已放大，然後以放大後的 AIG 作為 rewrite 與 CEC 的共同輸入。已驗證 EPFL hyp 的 AND 數從 214,335 增為 428,670，深度維持 24,801。 [AIG PR #28](https://github.com/swear01/AIG/pull/28)
