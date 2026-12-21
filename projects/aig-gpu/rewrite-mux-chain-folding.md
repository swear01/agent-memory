---
title: GPU rewrite 早期 mux 串折疊與 AND 差距
scope: projects/aig-gpu
status: active
created: 2026-12-08
updated: 2026-12-22
tags: [AIG, CUDA, rewrite, mux, refactor]
---

## 抽出 cone 會改變結果

追 6s163 的 AND 差距時，先固定第 1、2、7 步的完整快照，再抽同組 PO。先抽出再最佳化的結果不同：20100–20102 在兩套完整流程之後是 39 對 30 AND，先抽出再最佳化時主線可到 24。抽 cone 會移掉外部 fanout，改變是否能回收內層 mux。

## 同一回退值的雙層 mux

- 第 7 步快照上，同一回退值的雙層 mux 有約 4.8 萬個外層形狀需要 4 個新 AND，但逐根只能回收 3 個。
- 只在 `refactor -z` 改 cube 的 literal 順序，整圖差距仍在。

## 折疊 mux 串

- 早期 GPU rewrite 還能看見原本連續的 mux 串。
- 要求內層 mux 和通往它的分支只有一個使用者，可把同一回退值的 3–8 級折成一個 mux。
- 按 signed literal ID 串接控制訊號，讓 commit 的 strash 合併前綴。
- 固定第 1 步快照時，末步從 809,057／562 降到 717,898／547。
- 第 9 步仍回收多數額外 AND。應同時驗證第 2 步的 selector 形狀和第 9 步的實際縮圖。
