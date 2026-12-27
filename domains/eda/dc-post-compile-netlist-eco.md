---
title: "Design Compiler 合成後用 Tcl 改 netlist（ECO）：沒套上、接錯線，或檢查寫錯默默改掉邏輯"
scope: domains/eda
status: active
updated: 2026-12-28
tags: [design-compiler, eco, tcl, connect_net, size_cell, pin-swap, clock-gating, Z3, netlist]
---

在 `compile_ultra` 之後、寫 netlist 之前執行 Tcl，可以只改幾顆 cell 而不觸發重新 mapping。

## 沒套上

- 症狀：gate sim 和 STA 都過，但面積和能量跟基準完全相同。查 log 的完成行和 netlist diff。
- 此時 cell 名稱還是階層式（`u_cg/u_or`），寫出 netlist 後才變底線。照 netlist 裡的名字找會一顆都找不到；用 filter，或兩種寫法都試。
- 用 cell 型號篩選的步驟，要放在改尺寸的步驟之後，否則型號對不上。

## 接壞

- 新 cell 沿用舊名字，名字裡的 `/` 或 `[ ]` 會讓 DC 當成要建在某個子設計裡。先換成底線。
- 自動插入的 clock gate 包在自己的子設計裡，不能從頂層接它內部的線。先取它在頂層的輸入與輸出 net，刪掉整個子設計，再在頂層建新 cell。搬動 ICG 的功能風險見 [clock gating 結構](clock-gating-fanout-and-hold.md)。
- 找 flop 的 Q net 可能是空的，因為 DC 用了 QN。
- `add_to_collection` 從空 collection 開始累加會失敗，改用名稱 list。
- 套了某些 ECO 後再跑 `optimize_netlist -area`，DC 曾以 internal error 崩潰。先做面積最佳化，再套 ECO。

## 為功耗換輸入腳位

- 功耗模型裡，同一顆 cell 由不同輸入腳觸發的能量可以差好幾倍（例如全加器的 CI 對 A／B）。DC 不會為功耗挑腳位。把最忙或最晚到的線接到便宜的腳，面積不變，整體省了約 4%。
- 只有對稱的輸入可以互換。AOI／OAI 只能組內換，或兩個同大小的組整組換；mux 的資料腳不行。檢查時比對真實 net 名稱，去掉標點的名稱會撞名。
- 用翻轉率加 library 每腳能量算出的逐顆清單，效果明顯好於「最晚到的接 CI」這種簡單規則。
- 換腳會改變延遲，要重跑 setup、hold 和 clock gating。

# 檢查寫錯會默默改掉邏輯

在 DC 裡用固定的 cell／net 清單做 ECO，重新合成後名稱可能還在、接線已經不同。下列漏洞都讓腳本回報成功，實際上改了功能或留下斷線；多數是用假的 DC collection 在純 Tcl 裡重現的。

## 套用前的檢查
- **「換腳前後 net 集合相同」不夠。** OAI22 只換 A0 和 B0，集合不變但 `(a|b)&(c|d)` 變成 `(c|b)&(a|d)`。mux 的兩個資料腳也不能互換。要以整顆 cell 的**所有**輸入（含清單沒列的腳），依邏輯群組排成標準形再比。
- **併閘時，把外部輸入 net 混在一起排序比對也不夠。** 要逐腳確認哪條 net 接到哪顆 cell 的哪支腳，否則「哪個輸入被反相」會對調而不被發現。
- **名稱不要去掉標點再比。** `x_y` 和 `xy`、`U_12` 和 `U12` 會變成同一個。用完整名稱；要容忍改名時，正規化後撞名就跳過。先查全部 cell 的撞名，再篩 cell 類型，順序反過來會漏掉。
- **標準形用 Tcl list 比，不要用逗號串接。** net 名含逗號或分號時，不同接法會串成同一個字串。
- **空接的腳要直接拒絕。** 若用同一個佔位字代表空接，改前改後都一樣，檢查會通過。
- **「每條 net 只有一個 driver」不等於 driver 沒換。**
- **dry run 和正式套用要走同一段檢查。** 否則 dry run 說符合，套用時才跳過。

## Tcl 陷阱
- net 名叫 `NaN` 時，`expr {$a == $b}` 會報 domain error。比名稱用 `eq`／`ne`。
- `report`／`get_timing_paths` 會**每個 path group** 各回一條。slack 是 `{0.080 -0.010}` 這種 list 時，`$s < 0.05` 變成字串比較而回 false，違例就被放過。先取數值最小值。

## 修改中
- 新 cell **和新 net** 的名稱都要在動手前確認沒人用；先刪後建時撞名，會留下沒有 driver 的 net。
- 斷開 CK 再重接時，若重接失敗，CK 會懸空。先記下每支腳原本的 net，失敗就還原，還原後再讀回一次；還原也失敗要報 error，不能印「已還原」。
- `connect_net` 的 pin 和 net 要在同一層。頂層 flop 的負載可能在保留的子模組裡，先檢查兩端的階層再刪 cell。
- 用「D 和 Q 都是 0」省掉時脈時，只接受一般 DFF。DC 會把 scan flop 的 `SI` 當成一般資料用。
- 找 clock-gate enable 不能只看 `E`、`CK` 等腳名；用一般 NAND 搭的閘，enable 在資料腳。

## 證明腳本也會假成功
- 把 net 名轉成 Z3 變數時也不能去標點：`bc[0]` 和 `bc_0_` 會變同一個變數，把有反例的式子判成 UNSAT。

## 驗證方式
在純 Tcl 裡用假的 `get_cells`／`get_pins`／`connect_net` 跑回歸測試，不需要 DC license。測試集含：跨群組互換、空接、撞名、重接後讀回錯的 net。再對清單中的每種閘列舉所有改變功能的排列，確認都被拒絕。

每版還要跑：log 的套用數、SDF gate sim、propagated clock 的 STA。等價證明的範圍與多個 ECO 疊加見 [ECO 證明](eco-proof-vacuity-and-scope.md)。
