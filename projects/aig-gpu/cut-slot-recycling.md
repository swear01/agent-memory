---
title: AIG GPU cut 表依最後 fanout 回收 slot 不划算
scope: projects/aig-gpu
status: active
updated: 2026-12-06
tags: [AIG, CUDA, cuts, VRAM]
---

2026-12-06 在 f8c2961 上試過 CULS-fast 式「節點最後一個 fanout 列舉完就回收 cut slot、列舉途中就評估並只抄出勝者 cut」。結論：不做。

- 現行 `evaluate_roots`、`materialize`、`gather_winner_cuts` 都在整張表建完後才回讀 cut，只在列舉時回收，峰值不變；要回收就得把評估併進列舉。
- 用剛讀入的圖估，同時活著的 slot 約 3.5% AND；但 resyn2 鏈第一次 rewrite 在 balance 之後，twenty 同時活著約 825 萬 slot（1.1 GiB pool＋0.3 GiB 勝者表），不是估的 0.5 GiB。要用鏈上實際輸入的圖估生命週期。
- 原型 twenty 暖跑 3.45→5.91 s，NVML 只少 402 MiB。
- 原型 AND 少 2% 是錯誤：列舉按 level 走，回收卻用最大 AND 編號的 fanout 判斷，編號不跟 level 走，slot 被提前讓走。b19、netcard cec 不等價。AND 突然大幅變少先跑 cec，不要當成更好的選法。

細節：athena `~/aig-round3/cut-recycle/REPORT.md`。
