---
title: AIG GPU balance 的動態到達層數與暖跑顯存
scope: projects/aig-gpu
status: active
updated: 2026-12-07
tags: [AIG, CUDA, balance, profiling]
---

GPU `balance` 去掉長樹回退時，先用 sixteen 之類高共享圖對照單算子 AND 與深度。固定用舊快照的層數與雜湊配對，即使加一批，仍可能比 CPU 重建大得多。以正相唯一使用者劃分 AND 樹，沿原拓撲依賴等各個邊界就緒，用已重建的實際到達層數及共用雜湊配對，可保住共享。最淺葉找不到可重用配對時，可探查下一個同層葉，保留最小層數。EPFL 的窄深圖仍須單獨量，全部改用拓撲重建曾使 sqrt×8、hyp 整鏈慢一倍以上，所以小型短樹維持既有裝置路徑。

RTX 4090 上測完整 `resyn2` 時，至少在同一 CLI 程序重讀輸入做一個暖樣本。首次完成仍可能在第二次分配失敗。balance 的拆樹工作區用前綴和分配葉子區段，並和其他 pass 共用候選儲存，可避免留住另一份按全圖上界配置的替換記錄。驗證時分開記單算子與整鏈，存各樣本 AND、深度、位置 CEC 結果與顯存峰值。 [AIG PR #63](https://github.com/swear01/AIG/pull/63)

追 `resyn2` 深度差時，先插 `stats` 找到第一個分歧，再交換同一步的 AIGER 快照。確認重讀後的 AND、深度相符，分別跑兩套 rewrite 和 balance。Athena 的 twenty 在 `5d3e40c` 與 CULS-fast `6e858eb` 的第一個 balance 同為 94 層。固定 AIG 的第 5 步輸入後，第 6 步 AIG `rewrite -z` 到 96 層，CULS 到 81 層。各自輸出交給兩套 balance 都得到 92／70 層。後段 balance 的落差可能來自上一個 rewrite 提供的結構。同 gain 時選較淺是 AIG 既有規則。對照 CULS 時用 `abcs resyn2`，它的原生 `resyn2` handler 有額外步驟。完整逐步數據在 Athena 的 `~/aig-round4/depth/REPORT.md`。

追 oski15a08b00s-comb 約 1,200 層對 CULS 714 層的落差時，先做第 2 步 rewrite 之後的 refactor + balance 快照互換。AIG 的 1,220 層快照交給 CULS 後到 1,156／1,092 層，交給 AIG 兩步均為 1,220 層。反過來取 CULS 第 7 步的 953 層快照，AIG 的後三步可到 641 層。把 CULS rewrite 庫擴到這張圖仍約 1,200 層。診斷這種情形優先定位 refactor 的輸出結構與早期快照，再看後續 balance 或 rewrite 能利用哪些機會。原始對照與快照 SHA 在 Athena 的 `~/aig-round4/depth-small/REPORT.md` 與 `oski-crossover.jsonl`。

同一份 oski 第 2 步快照再做 refactor 消融。AIG 改為 MFFC-only 或從 PO 分區後，refactor 仍為 1,220 層，接 balance 約 1,219 層。只放寬舊節點重用到層數較低的前向 ID，結果與 AIG 原路徑相同。CULS strict level 模式仍為 1,156／1,092，虛擬時序檢查的預設模式在該快照亦沒有拒絕候選。CULS 把 cut 上限降到 6 葉可到 1,105／990，AIG 的 6／10／12 葉均維持 1,220。優先對齊相同臨界根的葉邊界和兩個相位輸出的 factor 結果，再查各自選中的替換。原始資料見 Athena 的 `~/aig-round4/depth-small/oski-refactor-windows.jsonl`。
