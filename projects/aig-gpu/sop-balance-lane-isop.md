---
title: SOP balance 的 32 lane 不要分批跳過 ISOP
scope: projects/aig-gpu
status: active
updated: 2026-12-14
tags: [AIG, sopbalance, GPU, rewrite]
---

`rewrite -d -K 6` 在窄層用 32 lane 分攤一個節點的 cut 配對（`sopbalance6.cu` 的 `fastest_group`）。曾試過每 L 對先看葉子是否已和 plain 或上一批保留的 cut 相同，相同就先不算 ISOP，lane 0 仍依序接受，這一批較早的配對拆掉那個 cut 再補算。

在 RTX 4090 上跟「每對都算 ISOP、lane 0 再過濾」成對比較，b19 和 b18 的 select 沒有變快（b19 約 118 ms 對 119 ms）。這段分批已拿掉，不要在沒有新的成對計時前加回去。

留下的是另外兩件事，在 PR #145 head 5d8e011：第四趟沿用第三趟選中 cut 的面積；plain AND 已達需求時間、且至少一個 AND fanin 的 fanout 是 1 時，可改選仍達標且 area flow 更小的 cut，平手留 AND。深度沒有變差。b19 從 182162 AND 降到 169742（深度 97），b18 從 91525 降到 85500（深度 97）。位元組仍會漂，用 ABC `cec` 判斷。
