---
title: ABC 用 double 放大 EPFL AIG 測資前先轉 SOP logic
scope: projects/aig-gpu
status: active
updated: 2026-12-22
tags: [AIG, ABC, EPFL, benchmark]
---

需要放大 EPFL 電路來測 AIG rewrite 平行化時，ABC 的 `double` 要讀 SOP logic。從 `strash` 直接接 `double` 會被拒絕，需先跑 `logic`，複製後再 `strash` 以輸出 AIGER。

```sh
abc -q 'read input.aig; strash; logic; double; strash; print_stats; write_aiger doubled.aig'
```

兩次 `double` 可連著跑得到四倍圖。用 `print_stats` 確認 PI、PO 與 AND 數已放大，然後以放大後的 AIG 作為 rewrite 與 CEC 的共同輸入。

放大圖的整圖 ABC `cec -n` 與 `cec -n -p` 若都逾時，可改做分區驗證：

- 依原電路的 PI／PO 數，把輸入和輸出投影成相同的連續獨立副本。
- 先核對原圖的 SHA、PI／PO 總數，以及各分區的完整覆蓋。
- 從每區的 PO 追 fanin，確認兩張圖都只引用該區的 PI。遇到跨區依賴就保留整圖驗證。
- 維持區內 PI／PO 順序，逐區跑 `cec -n`。每區都要有一整行以 `Networks are equivalent` 開頭。
