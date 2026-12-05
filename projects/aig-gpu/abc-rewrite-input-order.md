---
title: ABC rewrite 的 AIGER 重載順序會改變品質基準
scope: projects/aig-gpu
status: active
updated: 2026-12-05
tags: [AIG, AIGER, ABC, benchmark, resyn2, restrash]
---

比對 ABC `resyn2` 的單步結果或互換各步的 AIGER 快照時，記錄快照是否重載，以及是否在重載後再跑 `strash`。ABC 對已 strashed 的圖再跑 `strash` 時，會沿 DFS 重建物件 ID，後續 `rewrite` 按 ID 順序讀取每次替換後的圖。整鏈基準同一程序跑原腳本。對照單步時，兩個系統讀同一份雜湊已核對的 AIGER，並記下各自完整的前處理指令。 [ABC restrash 實作](https://github.com/berkeley-abc/abc/blob/4669be7aff551411bb05fe724389300818625205/src/base/abci/abcStrash.c) · [ABC rewrite 實作](https://github.com/berkeley-abc/abc/blob/4669be7aff551411bb05fe724389300818625205/src/base/abci/abcRewrite.c)

用 `print_stats` 確認每步輸入及輸出的 AND 數與深度。ABC 1.01 重讀同一份 6s163 的 balance AIGER 後，`read; rewrite` 輸出 862,343 AND，`read; strash; rewrite` 輸出 851,713 AND，兩者都是 871 層。原圖在同一 ABC 程序 `read; strash; balance; rewrite` 也是 862,343 AND。
