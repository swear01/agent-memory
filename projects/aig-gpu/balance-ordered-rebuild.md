---
title: AIG GPU balance 的動態到達層數與暖跑顯存
scope: projects/aig-gpu
status: active
updated: 2026-12-16
tags: [AIG, CUDA, balance, profiling]
---

GPU `balance` 去掉長樹回退時，先用 sixteen 之類高共享圖對照單算子 AND 與深度。固定用舊快照的層數與雜湊配對，即使加一批，仍可能比 CPU 重建大得多。以正相唯一使用者劃分 AND 樹，沿原拓撲依賴等各個邊界就緒，用已重建的實際到達層數及共用雜湊配對，可保住共享。最淺葉找不到可重用配對時，可探查下一個同層葉，保留最小層數。EPFL 的窄深圖仍須單獨量，全部改用拓撲重建曾使 sqrt×8、hyp 整鏈慢一倍以上，所以小型短樹維持既有裝置路徑。

RTX 4090 上測完整 `resyn2` 時，至少在同一 CLI 程序重讀輸入做一個暖樣本。首次完成仍可能在第二次分配失敗。balance 的拆樹工作區用前綴和分配葉子區段，並和其他 pass 共用候選儲存，可避免留住另一份按全圖上界配置的替換記錄。驗證時分開記單算子與整鏈，存各樣本 AND、深度、位置 CEC 結果與顯存峰值。 [AIG PR #63](https://github.com/swear01/AIG/pull/63)

追 `resyn2` 深度差時，先插 `stats` 找到第一個分歧，再交換同一步的 AIGER 快照。確認重讀後的 AND、深度相符，分別跑兩套 rewrite 和 balance。Athena 的 twenty 在 `5d3e40c` 與 CULS-fast `6e858eb` 的第一個 balance 同為 94 層。固定 AIG 的第 5 步輸入後，第 6 步 AIG `rewrite -z` 到 96 層，CULS 到 81 層。各自輸出交給兩套 balance 都得到 92／70 層。後段 balance 的落差可能來自上一個 rewrite 提供的結構。同 gain 時選較淺是 AIG 既有規則。對照 CULS 時用 `abcs resyn2`，它的原生 `resyn2` handler 有額外步驟。完整逐步數據在 Athena 的 `~/Documents/archive/aig-archive/aig-round4/depth/REPORT.md`。

追 oski15a08b00s-comb 約 1,200 層對 CULS 714 層的落差時，先做第 2 步 rewrite 之後的 refactor + balance 快照互換。AIG 的 1,220 層快照交給 CULS 後到 1,156／1,092 層，交給 AIG 兩步均為 1,220 層。反過來取 CULS 第 7 步的 953 層快照，AIG 的後三步可到 641 層。把 CULS rewrite 庫擴到這張圖仍約 1,200 層。診斷這種情形優先定位 refactor 的輸出結構與早期快照，再看後續 balance 或 rewrite 能利用哪些機會。原始對照與快照 SHA 在 Athena 的 `~/Documents/archive/aig-archive/aig-round4/depth-small/REPORT.md` 與 `oski-crossover.jsonl`。

同一份 oski 第 2 步快照再做 refactor 消融。AIG 改為 MFFC-only 或從 PO 分區後，refactor 仍為 1,220 層，接 balance 約 1,219 層。只放寬舊節點重用到層數較低的前向 ID，結果與 AIG 原路徑相同。CULS strict level 模式仍為 1,156／1,092，虛擬時序檢查的預設模式在該快照亦沒有拒絕候選。CULS 把 cut 上限降到 6 葉可到 1,105／990，AIG 的 6／10／12 葉均維持 1,220。優先對齊相同臨界根的葉邊界和兩個相位輸出的 factor 結果，再查各自選中的替換。原始資料見 Athena 的 `~/Documents/archive/aig-archive/aig-round4/depth-small/oski-refactor-windows.jsonl`。

後續在 `ab6222c` 重做同快照追蹤。CULS-fast MFFC refactor 的面積上限直接用 `nSaved`，所以普通 `rf` 也可選零增益。oski 的兩個臨界 PO 各有 64／128 個根選到零增益、少一層的互補相位。它把串接 mux 後的遮罩移到先到達的分支，延遲輸入到根由三層改成兩層。強制 CULS 正增益後，兩個 PO 都失去 64 層改善。AIG 對齊同一 cut 能得到等價且同層數的因式分解，預設面積預算卻捨棄這批候選。

只放寬 AIG 面積資格會讓重疊候選沿 ID 單向競爭，三輪各只提交臨界路徑前端的一筆。先排序縮短型零增益並以可重現的 ID 置換打散平手，同快照能由 1,220 到 1,042 層，再 balance 到 936。評估此類變更要看完整鏈。6s163 的快照交叉對照顯示第 3 步改形使後續 `rewrite -z` 的共享收益退步。oski 降到既有 1,024 層分派界線下之後，rewrite 改走層序 cut、balance 在部分輪次多做一次重建，成本會在 refactor 之後出現。分別量同快照算子與暖跑整鏈。 追蹤與量測見 Athena 的 `~/Documents/archive/aig-archive/aig-round4/refactor-depth/REPORT.md`。

在 `e69f743` 的實際層排程規則下，oski 約 1,209 → 751 層的深度原型仍在四次 rewrite 使用逐根獨立 cut。匯出的輸入有 469–664 個連續窄層，超過分層排程可接受的 256 層。這版暖跑 0.377 → 0.452 秒，成本集中在仍會再做一輪的第 7、10 步 balance，兩步中位耗時合計從 88.5 到 153.8 ms。遇到跨基準比較時，先從各步輸入快照重算實際 cut 決策，再檢查 balance 的第二輪。舊版的 rewrite 深度門檻解釋不了新版的主要開銷。 [分派消融 PR](https://github.com/swear01/AIG/pull/89) · [refactor PR](https://github.com/swear01/AIG/pull/90)

在 `0abcda0`，oski 暖鏈第 7、10 步的第二次 ordered rebuild 在追蹤樣本沒有減少 AND 或 PO 深度。Ridecore 第一輪追加重建省 12–31 AND。6s163 的第 10 步曾因此再少兩層，而且移除 ordered 重訪可透過第 8 步 refactor 的輸入結構，把整鏈深度從 554 推到 586。判斷是否保留重訪時，同時記首輪與追加輪的輸出指標、接下來三步的深度，以及局部規劃器的勝出和超容量樹數。oski 的短樹規劃沒有勝出，6s163 則同時有局部改善與超容量樹。用這兩個訊號保留後者的有序重建，oski 的兩趟額外 kernel 在 profile 消失。深度應看重測的分布，不能只看單輪中位數。 [AIG PR #91](https://github.com/swear01/AIG/pull/91)

在 AIG #92 追 oski 的深度時，先單獨切換兩次 `rewrite -z` 的 cut 列舉。只在這兩步保留分層 bottom-up cut 的試驗得到 546–549 層，所有 rewrite 強制分層的試驗為 643–646 層。正式規則按實際層寬算批次，`-z` 可把連續窄層拆成多個有界批次。查舊原型差距時逐步比較 cut 路徑和重建輸出，分別量 `rewrite` 與 `rewrite -z`。同輪嘗試把 balance 改為每 warp 領取工作，改善不穩。先探查編號最大的邊界葉，並在長樹 heap 內重用已讀到達層數，才把 oski 首步的 169–173 ms 降到 134–137 ms。 [AIG PR #92](https://github.com/swear01/AIG/pull/92)

移除窄深圖分派時，`hyp` 和 `div` 能檢出只在長型相依圖上發生的分析與提交成本。用單個 tile 的輪詢次數判定整批停滯，會在 6s299 還有其他 tile 前進時提前回到主機，暖鏈由約 0.43 秒變為 0.85–0.89 秒。輪詢時一併檢查裝置是否持續領取新 tile，可讓 6s299 回到約 0.45 秒，hyp 和 div 仍可分別維持約 0.040、0.013 秒。把主機圖和主機分析的 revision 分開，避免將僅回讀的快照誤作已分析。 [AIG PR #92](https://github.com/swear01/AIG/pull/92)

在 `0755c08`／RTX 4090 移除窄深圖主機路徑時，512 個節點一組的裝置共用記憶體輪詢與順序掃描，完整 hyp 暖鏈分別約 679、605 ms，主線約 74 ms。順序掃描加上裝置 ready queue 拓撲重排後，hyp 約 1.31 秒、div 約 0.92–1.08 秒。把主機的順序掃描直接搬進 GPU block，仍受跨組相依與路徑序列限制。hyp 一條最長路徑只有 35% 節點為單 fanout，div 約 6%，只壓縮單 fanout 鏈不足以涵蓋兩圖。追這條路時先分開量層數分析、成環檢查和提交後重編號，並以每圖暖鏈確認品質。原始樣本及原型在 `~/Documents/archive/aig-archive/aig-round4/all-gpu/`。

調整 AIG 的 CUDA 走訪粒度前，先核對 launch 的執行緒數和節點編號的步距。基於 `410f5f4` 的實驗把 `rebuild_balance`、`rebuild` 的 block 同時縮到 64，後者的 `tile_traverse` 仍按 `kBlockSize`（128）計算 offset，會漏掉半批節點，讓 `des_perf` 的短樹路徑等不到輸入。調平行度可先固定 block 大小，只改 grid 或讓每個 warp 獨立取 32 個節點。比較時同時測長樹與短樹，並用 33、129 個 AND 的鏈檢查尾批。用 Nsight 分開看單步和完整 `resyn2rs` 的四次 `rebuild_balance`，加倍 block 數在 netcard 首次 balance 較快，四次合計反而較慢。按相依關係重建時，共用雜湊的可見配對會隨排程改變，需另比 AND 分布和 CEC。

調整常駐分析的 grid 時，先跑 `test_gpu_deep` 的 `ripple_ladder`，確認 `analysis.ranked()` 仍會觸發。走訪只在還有未領取的 tile 時檢查停滯。直接拉高 worker 上限，可能在第一次檢查前就領光窄深圖的工作，層數正確卻跳過排名。從 `f665b96` 測試時，增派 worker 前要求每個 worker 至少分得到兩個 tile，就能保留這條回退路徑。另用完整流程裡重新編號的圖測正向與反向時間，原始輸入上最快的正向配置在重編號後可能變慢。[走訪的停滯條件](https://github.com/swear01/AIG/blob/f665b96/src/gpu/tiles.cuh#L84-L100) · [深圖測試](https://github.com/swear01/AIG/blob/f665b96/tests/gpu/test_gpu_deep.cpp#L544-L548)
