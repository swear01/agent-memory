---
title: "壓 RTL 的能量×面積：量 glitch 與 clock gate，有效做法與死路"
scope: domains/eda
status: active
updated: 2026-12-28
tags: [low-power, glitch, clock-gating, design-compiler, primetime, saif, energy, area]
---

來自一顆約 7 萬 µm²、0.13 µm、沒有 SRAM 的小型資料處理核心，兩百多版實測。分數＝能量 × 面積，能量由 SDF gate sim 加 PrimeTime 算，漏電占比很小。換製程或架構要重量。

## 先量

- **glitch：** 同一份 netlist 跑一次有 SDF、一次零延遲的 gate sim，功耗相減（這顆約 18–20%）。依暫存器端點歸因後再動手，憑感覺猜的區塊常猜錯。各個錐會共用 cell，不能直接相加。
- **clock gate：** 統計每顆 ICG 收到與放行的 clock 次數。放行超過 90% 的等於白付固定成本；把其中很少變動的暫存器拆出來單獨 gate，一直在動的拿掉 enable。
- **打平門檻：** 先算「多 1,000 µm² 要省幾 nJ」和「空等一拍值多少能量」。
- **mapping 雜訊：** 改一處 RTL，DC 會連沒動到的區塊也重新 mapping，總能量漂約 0.5%，個別區塊更多。看改動真正碰到的區塊，並在相鄰幾個週期各跑一次。小於雜訊的改動改做 [post synthesis netlist eco energy](post-synthesis-netlist-eco-energy.md)；比較 RTL 時兩邊都用未套 ECO 的版本。

## 有效

- latch 型 clock gate 換成 [or style clock gating](or-style-clock-gating.md)。
- 大塊組合邏輯（乘法器、位移器）前加暫存器，讓輸入每筆資料只變一次；兩個運算元都儘量直接從 flop 出來。先相減再位移，不要反過來。
- 晚到的選擇訊號提早一拍算好放進 flop，否則 glitch 掃過大片 mux。
- 常變的輸入匯流排只送到正在寫的那組 flop；用不到的功能凍結輸入。
- 計數器高位只在進位時給 clock。拆太細會被新增的閘吃掉。
- 給 DC 它推不出來的位寬上界（先證明或窮舉）。省的面積曾是紙上估計的 2–5 倍，因為後面的位移器一起縮小。

## 變差或無效

- **砍拍數、合併階段。** 閘控做好後，空等一拍只有平均一拍的約 15%；把兩拍的組合邏輯接在一起，乘法器的 glitch 會灌進後級，拍數少 25%，該功能能量反而多約 14%。增加有運算的拍數也會輸。
- **加隔離前沒查輸入有沒有在動。** 本來就不動時，AND 是純成本。強制歸零會多出「舊值→0→新值」的翻轉，常比濾掉的還多。
- **半週期共用乘法器、負緣暫存器擋 glitch。** 翻轉加倍，或合成器為半週期路徑放大 cell。
- **換乘法器架構。** Booth、Dadda、Wallace、prefix adder 都輸給原本的 carry-save 樹加 ripple。
- **換儲存結構省 flop。** 讀取 mux 抵銷掉。先單獨合成讀取 mux 就能判斷。
- **凍結單獨合成的區塊**：比留在整體裡合成更大。
- **週期**：動態能量與頻率無關，放寬到面積不再下降即可，再長漏電會反超。
- **SAIF 功耗最佳化**：不給 SAIF 時沒有作用；給了也沒改善，寬鬆週期下 netlist 完全相同。相對路徑的 SAIF 可能找不到，用絕對路徑；testbench 的 `$finish` 會讓 VCS 在 UCLI 輸出 SAIF 前結束。
- **拿掉暫存器或併拍後能量反而多一到兩成。** 那排暫存器同時是 glitch 屏障。先量「閒置一拍」的能量再和一次主要運算比；閒置遠小於運算時，省拍數不值得。
- **時脈閘。** 自己包成模組並寫死驅動力的，DC 因 ideal network 與 dont_touch 不會幫忙選尺寸，要另外掃。拿掉上層閘會讓下游 flop 提早送出資料，後面組合邏輯的 glitch 可能把省下的賠回去，要看整個下游 cone。
- **PrimeTime 報告可能沒有計入直接接在時脈 port 上的 net。** 搬時脈負載前先核對各 power group 加總，才知道省下的是真的，還是移到沒計入的地方。

相關：[primetime power blackbox submodules](primetime-power-blackbox-submodules.md)、[clock gating fanout and hold](clock-gating-fanout-and-hold.md)、[dc evaluating small area changes](dc-evaluating-small-area-changes.md)

私人細節：用 `qmd.sh --private` 搜尋「rtl energy area optimization」。
