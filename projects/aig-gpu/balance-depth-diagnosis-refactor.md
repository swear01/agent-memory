---
title: AIG 深度差的診斷：快照互換、refactor 候選與 rewrite cut
scope: projects/aig-gpu
status: active
updated: 2026-12-22
tags: [AIG, depth, refactor, rewrite, balance, resyn2]
---

追 `resyn2` 深度差時，先插 `stats` 找到第一個分歧，再交換同一步的 AIGER 快照。重讀後要確認 AND、深度相符，才分別跑兩套 rewrite 和 balance。對照 CULS 時用 `abcs resyn2`，它的原生 `resyn2` handler 有額外步驟。同 gain 時選較淺的結果是 AIG 既有規則。

## 後段落差來自上一步的 rewrite 結構

- Athena 的 twenty 在 `5d3e40c` 與 CULS-fast `6e858eb` 的第一個 balance 同為 94 層。
- 固定 AIG 的第 5 步輸入後，第 6 步 AIG `rewrite -z` 到 96 層，CULS 到 81 層。各自的輸出交給兩套 balance 都得到 92／70 層。後段 balance 的落差可能來自上一個 rewrite 提供的結構。
- 完整逐步數據在 Athena 的 `~/Documents/archive/aig-archive/aig-round4/depth/REPORT.md`。

## oski15a08b00s-comb 約 1,200 層對 CULS 714 層

- 先做第 2 步 rewrite 之後的 refactor + balance 快照互換。AIG 的 1,220 層快照交給 CULS 後為 1,156／1,092 層；交給 AIG 兩步仍為 1,220 層。
- 反過來取 CULS 第 7 步的 953 層快照，AIG 的後三步可到 641 層。把 CULS 的 rewrite 庫擴到這張圖仍約 1,200 層。
- 診斷這類情形時，優先定位 refactor 的輸出結構與早期快照，再看後續 balance 或 rewrite 能利用哪些機會。
- 原始對照與快照 SHA 在 Athena 的 `~/Documents/archive/aig-archive/aig-round4/depth-small/REPORT.md` 與 `oski-crossover.jsonl`。

## refactor 消融（oski 第 2 步快照）

- AIG 改為 MFFC-only 或從 PO 分區後，refactor 仍為 1,220 層，接 balance 約 1,219 層。只放寬舊節點重用到層數較低的前向 ID，結果與 AIG 原路徑相同。
- CULS strict level 模式仍為 1,156／1,092；虛擬時序檢查的預設模式在該快照也沒有拒絕候選。CULS 把 cut 上限降到 6 葉可到 1,105／990；AIG 的 6／10／12 葉都維持 1,220。
- 比較時先對齊相同臨界根的葉邊界與兩個相位輸出的 factor 結果，再查各自選中的替換。原始資料：Athena 的 `~/Documents/archive/aig-archive/aig-round4/depth-small/oski-refactor-windows.jsonl`。

## 零增益候選與面積資格

- CULS-fast 的 MFFC refactor 面積上限直接用 `nSaved`，所以普通 `rf` 也可選零增益候選。oski 的兩個臨界 PO 各有 64／128 個根選到零增益、少一層的互補相位。它把串接 mux 後的遮罩移到先到達的分支，延遲輸入到根由三層改成兩層。強制 CULS 正增益後，兩個 PO 都失去 64 層改善。
- AIG 對齊同一 cut 能得到等價且同層數的因式分解，但預設面積預算捨棄這批候選。
- 只放寬 AIG 的面積資格，會讓重疊候選沿 ID 單向競爭，三輪各只提交臨界路徑前端的一筆。改為先排序縮短型零增益，並以可重現的 ID 置換打散平手，同一快照可由 1,220 降到 1,042 層，再 balance 到 936。
- 評估此類變更要看完整鏈。6s163 的快照交叉對照顯示，第 3 步改形會讓後續 `rewrite -z` 的共享收益退步。oski 降到既有 1,024 層分派界線以下後，rewrite 改走層序 cut，balance 在部分輪次多做一次重建，成本會出現在 refactor 之後。分別量同快照算子與暖跑整鏈。
- 追蹤與量測見 Athena 的 `~/Documents/archive/aig-archive/aig-round4/refactor-depth/REPORT.md`。

## 分層排程與 rewrite -z 的 cut

- 在 `e69f743` 的實際層排程規則下，oski 約 1,209 → 751 層的深度原型，四次 rewrite 仍用逐根獨立 cut。匯出的輸入有 469–664 個連續窄層，超過分層排程可接受的 256 層。暖跑 0.377 → 0.452 秒，成本集中在仍會再做一輪的第 7、10 步 balance（兩步中位耗時合計 88.5 → 153.8 ms）。舊版的 rewrite 深度門檻解釋不了新版的主要開銷。
- 只在兩次 `rewrite -z` 保留分層 bottom-up cut 時為 546–549 層；所有 rewrite 都強制分層則為 643–646 層。正式規則按實際層寬分批，`-z` 可把連續窄層拆成多個有界批次。
- 跨基準比較時，先從各步輸入快照重算實際 cut 決策，再檢查 balance 的第二輪。查 `rewrite` 與 `rewrite -z` 的差距時，逐步比較 cut 路徑與重建輸出，分別量兩者。
- 同輪嘗試把 balance 改為每 warp 領取工作，改善不穩定。
