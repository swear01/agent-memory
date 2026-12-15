---
title: SOP balance 的 ISOP 快取碰撞、32 lane 排程與等價驗證
scope: projects/aig-gpu
status: active
updated: 2026-12-15
tags: [AIG, sopbalance, GPU, rewrite]
---

`sopbalance6.cu` 的 `cached_shape` 重算很多時，第一趟分開計數新插入、命中、已認領但尚未發布、探測用盡。探測用盡可能發生在低占用率。舊式 `(truth * 常數 >> 32) & ((1 << 18) - 1)` 沒有混入真值表最高 14 位，先看相同容量改取乘積高位是否消掉碰撞，再用多個不同輸入排列的電路合併測接近滿載的情況。保留完整 key 比對，熱路徑不要等另一個 lane 發布。用未插樁版本計時，排除暖機，對照同一輸入的首輪非時間欄位及 ABC `cec`。原版重跑也可能有 AIGER 位元組差異。[快取與驗證實作](https://github.com/swear01/AIG/commit/282cb34019cfa39db42536c7fb816d104faae42b)

下列較早的實驗針對 lane 0 依序接受的版本。[PR #151](https://github.com/swear01/AIG/pull/151) 已改為每個 lane 保留一個 cut 並共同投票，評估新排程時需重新量測。

`rewrite -d -K 6` 在窄層用 32 lane 分攤一個節點的 cut 配對（`sopbalance6.cu` 的 `fastest_group`）。曾試過每 L 對先看葉子是否已和 plain 或上一批保留的 cut 相同，相同就先不算 ISOP，lane 0 仍依序接受，這一批較早的配對拆掉那個 cut 再補算。

在 RTX 4090 上跟「每對都算 ISOP、lane 0 再過濾」成對比較，b19 和 b18 的 select 沒有變快（b19 約 118 ms 對 119 ms）。這段分批已拿掉，不要在沒有新的成對計時前加回去。

留下的是另外兩件事，在 PR #145 head 5d8e011：第四趟沿用第三趟選中 cut 的面積；plain AND 已達需求時間、且至少一個 AND fanin 的 fanout 是 1 時，可改選仍達標且 area flow 更小的 cut，平手留 AND。深度沒有變差。b19 從 182162 AND 降到 169742（深度 97），b18 從 91525 降到 85500（深度 97）。位元組仍會漂，用 ABC `cec` 判斷。
