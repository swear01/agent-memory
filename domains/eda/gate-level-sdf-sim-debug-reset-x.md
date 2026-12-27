---
title: "Gate sim 開機 X：同一份 RTL 有的 netlist 過、有的卡死"
scope: domains/eda
status: verified
updated: 2026-12-28
tags: [reset, x-propagation, sync_set_reset, xprop, formality]
---

# Gate sim 開機 X：同一份 RTL 有的 netlist 過、有的卡死

症狀：RTL（含 `-xprop`）全過、等價檢查也過，gate sim 沒有輸出或跑到逾時，常常 0 timing violation。先照 [gate level sdf sim debug](gate-level-sdf-sim-debug.md) 的分類排除時序。

**「上一份過了」不能沿用。** 合成怎麼映射是碰運氣：相同 RTL 只改一點設定、多做一次面積回收（`optimize_netlist -area`）或 APR 的 restructure，都可能讓 X 變得清不掉。合成後、面積回收後、CTS 後、繞線後與交付版都要各自檢查，並修掉源頭。

## 找第一個 X

- probe 從 reset 放開後才開始記，並先初始化比較值，否則列印額度被正常的 X 用完，或什麼都印不出來。
- 驗根因：只對可疑 bit deposit 或強制一拍再釋放，和未介入的對照組比。帶著這個介入跑完所有案例，看有沒有第二個漏點。正式驗證用未 force 的 netlist。
- 看到整顆 SRAM 變 X，先查位址：有些 model 在致能時只要位址有一個 bit 是 X 就清掉全部內容。
- 監測 SRAM 位址要在 macro 自己的 CLK 腳邊緣、且 CEN 有效時取樣；用系統時脈取樣會誤報。

## 常見來源

- 沒有 reset 的計數器、index、valid／tag pipeline、請求與忙碌訊號形成的迴圈。只在少用模式才動的也算：DC 可能讓它和載入階段的 SRAM 位址共用邏輯，寫壞不相干的資料。
- 沒寫過的資料：資料寬度不是 lane 數的整數倍時，最後的 padding lane；第一次寫入前就被讀到的陣列。
- **合成把 reset 做成 `q | ~q` 之類的形式**：同一個閘或相鄰幾顆 cell 同時吃到 x 與 ~x，二值正確、等價會過，四態永遠是 X。原生 mux 拆成 AOI 也會這樣。
- reset 先打一拍再分發時，副本沒列進 `// synopsys sync_set_reset`，被併進 next-state 邏輯。

## 結構檢查

- 每份新 netlist 掃「flop 的 Q 經組合邏輯回到自己的 D，且兩種極性匯進同一處」。只比同一顆 cell 的兩支腳會漏，要往前追約三層、跨多顆 cell；會有誤報，用已知正常的 netlist 比差異，最後以完整 pattern 的 gate sim 為準。
- 另一種寫法：每顆該被 reset 的 flop，其他輸入為 X 時仍要變成已知值。
- 進佈局前跑一個完整 pattern 的零延遲 gate sim 並核對拍數。STA 與很短的模擬看不到卡死。不計分或少用的模式也要跑。

## 修法

- 首選在 RTL 給定值：控制用的計數器與狀態一律同步 reset，或加「已見過第一筆」旗標；超出有效寬度的 lane 讀出後清 0。
- 在讀取端用 `x & enable` 遮 X 可能被 DC 化簡掉，面積完全沒變就是跡象。手放的 AND 也會被併回 complex gate：加 `set_dont_touch`，並查它的 Y 是否直接接到 D。
- 不要把所有 reset 副本都列進 `sync_set_reset`。DC 會把 set／reset 閘硬放在最晚到的 D 前面，WNS 與面積都變差。只讓出問題的 flop 改用已列入的那個副本。
- netlist 上修：換成功能相同的原生 mux cell 並用四態模型窮舉輸入，或在 D 前加 AND 用 reset 關掉（時序通常優於換成有 reset 的 flop）。改完再回收面積會重新產生，要再掃。
- 改成 async reset 會多出 recovery 問題，見 [gate level sdf sim debug sta mismatch](gate-level-sdf-sim-debug-sta-mismatch.md)。
- 用補讀來解初始化 X 時，另測「記憶體已預載、位址仍是 X」，補讀可能清掉內容。
- 二值等價證明不涵蓋 X 行為，ECO 後要另做自然 reset 檢查。

## 強制 X 測試失敗，是不是模擬太悲觀

除了用全 0、全 1、交錯與隨機初值都通過且週期數不變，還要兩個證據：只把可疑的閘換成四態安全的等價寫法就全過；未 force 的自然開機在原始 netlist 上也過。任何一組 0/1 會卡住就是真的錯。原本的失敗照實記錄。
