---
title: "Design Compiler 逼近最小週期：掃描不單調、何時停、何時改 RTL"
scope: domains/eda
status: active
updated: 2026-12-28
tags: [design-compiler, compile_ultra, retime, WNS, period-sweep, uncertainty]
---

# Design Compiler 逼近最小週期

流程：一次 `compile_ultra`，接約 12 次 `compile_ultra -incremental -retime`。

## 掃描結果不單調

RTL、腳本、library 都相同，只差 1–3 ps，結果可以完全不同：

| period (ns) | setup 違規 | WNS (ns) |
|---|---|---|
| 1.793 | 4027 | −0.0981 |
| **1.797** | **0** | 0 |
| 1.799 | 3321 | −0.067 |
| **1.801** | **0** | 0 |

- 放寬週期不保證收斂，DC 會把多出的 slack 拿去縮面積。
- 差幾 ps 時，以 1 ps 為格點平行掃，比換配方有效。但這是抽籤：一次 36 個點、六種配方沒有任何一點乾淨。先定好停損的點數。
- 每個 RTL 要自己掃，某配方在 A 有效不能推到 B。改名稱不會換結果。

## 加跑 incremental

- 接近收斂時有效（某案 13 輪剩 19 條違規，17 輪為 0）；卡在 0.07–0.08 ns 平台時無效。看第 5–12 輪的 WNS／TNS 決定要不要跑完。
- 第一次達標就存 DDC、網表、SDF 並停止：有一次第 7–16 輪 WNS 都是 0，第 20 輪退到 −0.0064 ns，沒存檔而整條作廢。
- 最後修 hold 的步驟可能毀掉 setup，之後要重看。
- 達標判斷同時看 WNS 和違規數，門檻設在 −1 fs：`< 0` 會把 −1e-6 ns 的捨入雜訊算進去，讓已收斂的迴圈停不下來。
- 要交付的結果從頭跑完整 tcl，不要接舊 ddc。

## 過度約束與 uncertainty

- 用較緊的週期或 uncertainty 合成、再以目標值重算，等於重抽一次，不是單調改善：有兩版因此通過，也有違規由 5 條變 324 條。
- 整體週期壓緊可能只多面積而沒變快（1.80 對 1.90 ns 多約 6 萬 µm²）。只對真正緊的路徑加嚴。
- WNS 在 1.83 與 1.87 ns 都約等於負的 uncertainty（−0.1）時，小幅放寬沒用，該案要放到 1.95–2.05 ns 才乾淨。
- 只差幾十 ps 時，可用稍長的週期對同一網表重算，不必重編。這會讓合成週期和申報週期不同，**先確認規則允許**，gate sim 也要在新週期通過。

## 什麼時候該改 RTL

- **看第一次 compile 結束時的 WNS。** 基準 −0.13 而新版 −0.87，之後 12 次 retime 也救不回來。先只跑一次 compile 再決定要不要開整批。
- **slack 幾乎不隨週期改善，** 就是固定的組合邏輯或回授迴圈，不是週期太緊。把那段控制邏輯改成用暫存器後，同一設計由 −0.20 直接收斂。
- **先算 SRAM Q 直接接 flop 的下限：** clk→Q + setup + uncertainty，另看 macro 的 min_period。低於它的週期不用掃。
- 失敗終點總是同一兩顆暫存器，是 retime 落進壞的局部解，見 [第一次 compile 鎖定](dc-hand-instantiated-arithmetic-and-retime.md)。
- 新增邏輯可能拖垮整張 timing 而自己不在最差路徑裡，只修那段 path 救不回來。
- 針對單一路徑改 RTL 常被合成重組回原樣：117 個目標端點只有 20 個變快。看整顆合成後的同一批端點，不看 yosys 層數。

報告數字怎麼讀見 [假的 0 violation](design-compiler-false-clean-and-closure-lottery.md)。
