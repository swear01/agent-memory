---
title: GPU rewrite 子圖庫的局部 gain 不等於整批共享收益
scope: projects/aig-gpu
status: active
updated: 2026-12-08
tags: [AIG, CUDA, rewrite, NPN, CULS]
---

替換 NPN 子圖庫後整鏈 AND 回歸時，先固定第一個分歧 pass 的輸入快照，再比較各根的預估 gain 與提交後的 AND。零增益替換可在批次實體化與 strash 時共用新結構，逐根預估 gain 不包含這筆收益。Ethernet 的固定第 5 步快照用 ABC 或 CULS 評估第 6 步時，CULS 局部候選總 gain 較高，實際卻少消除約 7,300 AND。

在同一份快照逐類換回原庫時，代表真值 `0x035f`（class 91）單獨恢復 ethernet 約 7,350、netcard 約 3,000 個 AND。這類含相同 4 AND／3 層的不同 ABC／CULS 形狀。保留原形狀、合併其他類別的候選庫，並交錯驗證所有圖。直接依本地 AND 和深度做全庫支配剪枝曾讓三張大圖回到約 88–99 層。對這種回歸先交換單一 NPN 類別，不用圖的大小或層寬猜測根因。 [AIG PR #88](https://github.com/swear01/AIG/pull/88)

## 多級 mux 的共享會在早期改寫決定

追 6s163 的 AND 差距時，先固定第 1、2、7 步完整快照，再抽同組 PO。20100–20102 在兩套完整流程之後是 39 對 30 AND，但先抽出再最佳化，主線可到 24。抽 cone 移掉外部 fanout，會改變是否能回收內層 mux。對同一個回退值的雙層 mux，第 7 步快照有約 4.8 萬個外層形狀需要 4 個新 AND，逐根只能回收 3 個。只在 `refactor -z` 改 cube 的 literal 順序，整圖差距仍在。

早期 GPU rewrite 還能看見原本連續的 mux 串。要求內層 mux 和通往它的分支只有一個使用者，可把同一回退值的 3–8 級折成一個 mux，按 signed literal ID 串接控制訊號，讓 commit strash 合併前綴。固定第 1 步快照，末步從 809,057／562 降到 717,898／547。第 9 步仍回收多數額外 AND，應同時驗證第 2 步的 selector 形狀和第 9 步的實際縮圖。 [AIG PR #94](https://github.com/swear01/AIG/pull/94)
