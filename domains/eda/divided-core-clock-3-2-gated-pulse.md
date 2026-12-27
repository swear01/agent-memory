---
title: "晶片內部自己產生核心時脈（例如 I/O 快 1.5 倍）：約束、跨域、脈寬與輸出延遲"
scope: domains/eda
status: active
updated: 2026-12-28
tags: [generated-clock, clock-gating, ICG, CPPR, Innovus, SDF, pulse-width, testbench]
---

情境：I/O 用快時脈（週期 P），核心和 SRAM 用由它閘控出來的 1.5P 時脈。小型測試電路做過多輪佈局與 SDF 模擬；整顆晶片的佈局未驗證。

## 約束與跨域

- 波形是高 0.5P、週期 1.5P：`create_generated_clock ... -edges {1 2 4}`，掛在產生器輸出閘的 pin。讀回週期與波形確認。
- **只在兩邊邊緣對齊時傳資料。** 每個快時脈都取樣核心資料時，最短間隔只有 0.5P，實例怎麼放寬都失敗；對齊才取樣是 1.5P，只多幾拍。
- **相位環只留一份。** 產生器和跨域邏輯各有一份時，兩份可能差一拍看到 reset 放開，之後一直錯位，而且不一定有 timing violation。

## Reset

- reset 放開後只剩幾十 ps 到下一個邊緣時，相位環會取到 X 且不會恢復。用放寬週期做的 STA 看不到，要在真實週期檢查所有從 reset 出發的路徑。讓環的時脈稍晚、reset pin 靠近產生器可以解決。
- 核心時脈在 reset 期間可能是停的，同步 reset 收不到；用快時脈域的初始化旗標重置核心。

## 高電位很短

- 每經過一顆 clock gate，高電位會再被吃掉它的上升延遲，最小的 flop 可能因此違反 min pulse width。佈局後要檢查每顆閘後的 high pulse。
- 禁用最小的暫存器。clock gate 不是越大越好：CTS 曾幾乎全選最大尺寸，那顆的延遲反而最大。限制 `clock_gating_cells` 的尺寸清單，逐級比。
- 合併 clock gate 或放大 `max_fanout` 省面積，也會吃脈寬；合成面積變小不代表佈局後可用。

## STA 和模擬的落差

- useful skew 可能從快時脈域的路徑借走時間。關掉它並修了慢邏輯後，SDF 模擬才第一次跑完。
- 開 CPPR 會把兩條時脈支路的延遲差算掉，簽核另看不含 CPPR 的數字。
- **換週期重算 STA 會偏樂觀。** 同一路徑用匯出 SDF 的約束週期算是負的，直接把時脈改成目標週期重算卻是正的，差在串擾估算；SDF 模擬跟著前者。用匯出時的 slack 扣掉週期差來估。
- **0 violation 仍可能輸出錯**：ICG 的 enable 太晚會晚開一整拍而不報；也有輸出 flop 在較慢的週期報錯、較快時反而不報。每個週期都比對輸出資料。

## 輸出延遲超過一個 I/O 週期

- 症狀：測試端看到的 ready 晚一拍，第一筆資料被送兩次。寬鬆週期或零延遲的模擬全部通過。
- 做法：在 testbench 給輸出加上實際延遲，用目標週期跑，並留一份已知有錯的版本當對照。
- RTL 修法是讓 ready 在 reset 後提早一拍升起，不必增加總拍數。

測試電路的假負載若沒有接到輸出，佈局工具會整塊刪掉，密度和時脈樹都失真。先把它接回資料路徑。

私人細節：用 `qmd.sh --private` 搜尋「divided core clock 3 2 gated pulse」。

相關：[gate level sdf sim debug clock gate latch](gate-level-sdf-sim-debug-clock-gate-latch.md)、[innovus floorplan cts pitfalls](innovus-floorplan-cts-pitfalls.md)
