---
title: "DC 或 reclaim 省下的面積，佈局後還剩多少：最小驅動面積、實例與做法"
scope: domains/eda
status: active
updated: 2026-12-28
tags: [design-compiler, innovus, area, area-reclaim, optimize_netlist, wire-load, die-size]
---

情境：為了縮 die 而改 RTL 或 DC 設定，DC 報告面積變小，Innovus 擺完或做完 area reclaim 後卻幾乎沒變。

- **原因：Innovus 會重新決定每顆 cell 的驅動。** DC 在 wire-load model 下加的 upsizing 大多被拿掉，再依實際繞線重買。多種面積導向設定的合成結果由 796k 到 849k µm²，pre-CTS 縮小後都落在 650–656k。
- **DC 差值不能換算，連正負號都可能反。** 省 31k 的 placed 只省 4.1k；省 24k 的回收後反而多 6.9k；也有 DC 只省 5.4k 而 placed 省 14.0k 的。每個改動都要跑到 pre-CTS／回收後才算數。合成階段小於約 1% 的節省通常留不到佈局。
- **換小 cell、`optimize_netlist -area` 的收益多半消失，真的拿掉的 FF 和邏輯較可靠。** 但拿掉 FF 若讓某組訊號扇出變大，工具會放大其他元件，總面積反而增加。
- **初篩用「最小驅動面積」。** 把網表每顆 cell 換算成同 family 最小驅動的面積再加總。這個值從 DC 到 routed 幾乎不變，代表真正的邏輯結構。改動若沒讓它下降，通常不值得跑 APR；下降了也只是必要條件。
- **沒達時序的面積不能比。** 可能因硬撐時序的 upsizing 而偏大，也可能因工具放棄時序而假性偏小。先在寬鬆週期量功能本身的面積，再在同一個目標週期比兩邊都收斂的點。
- **wire-load model 偏悲觀，會讓 DC 選較重的結構。** 拿掉它或用 topographical，合成面積都變小，但整顆設計回收後幾乎沒差。
- **clock gate 的面積會高估。** DC 插的 ICG 會被 CTS 合併（實例 291 顆變 69 顆），用合成面積自動算 row 數會偏大。自動 clock gating 本身在縮小後仍省 21–29k，但要先通過 [gate sim](clock-gating-fanout-and-hold.md)。

放不放得進版面，用縮面積之後的 cell 面積除以 row 面積判斷，並固定同一個算法。

## 自寫面積腳本與 macro 面積

- **不認得的 cell 要報錯停止，不能當成 0。** 對照表漏了一種 scan flop，換用該 cell 的版本就憑空「省」了約 3 萬 µm²。面積直接從 `.lib` 讀，宣布省面積前和 Innovus `report_area` 對帳。
- **macro 面積有三種數字：** `.db` 的 area、LEF `SIZE`、Innovus 報的 blockage（OBS）面積，同一設計可差約 25%。算 die 要用 LEF `SIZE` 加實際 pitch，引用時註明來源。

# 佈局後剩多少的實例

數字來自約 1.1M µm² 標準元件、以 SRAM 為主的設計，只供判斷方向。

## 只縮元件：多半長回來

| 縮小方式 | 合成或 reclaim 後 | 佈局後 |
|---|---|---|
| reclaim 週期放寬約 5% | −22.4k µm² | 全部長回來（最終 +0.8k） |
| 合成週期放寬 | −11.4k | post-CTS 只剩 −1.3k，setup 違例 402 → 754 |
| 同上，floorplan 寬一點 | — | 保留 −10.7k，但可達週期沒變短，違例更多 |
| `optimize_netlist` | −26.4k | 繞線前長回 45–63%，面積×時間沒有淨收益 |
| 縮小 clock gate cell | −6.6k | CTS 重建這些 cell，沒有效果 |

原因：電路結構沒變，只是 drive 變小。`optDesign` 用較緊的週期最佳化時又把 drive 加回來，佈局工具自己也會做同類的縮小。

## 真的拿掉邏輯：可能留得住，但要扣掉新增的部分

- 留得住的例子：拿掉暫存器和邏輯，合成省 91k，佈局後仍有約 84k；另一例合成少 2.1%，擺放後少 3.0%。
- 沒留住的例子（同一套 reclaim 後比較）：資料通道重寫 −49.2k → **+5.5k**；移除一批暫存器並改組合邏輯 −28.9k → −3.2k；FF 由 384 減為 128 顆 → +2.0k，因為組合邏輯多了 10k。
- 估算時把移除與新增的暫存器、選擇邏輯分開列。

## 做法

1. 新舊 RTL 都跑同一套 reclaim 或 placement 後再比，並先訂門檻，例如至少省下一個 row 才開完整 APR。判準是 APR 後的 std 面積和最終密度，不是 DC 的 cell area。
2. 少一列放不放得下，看最終密度。該設計每少一列，密度約多 1 個百分點；密度提高後 reg-to-reg setup 和 macro 時脈的 low pulse 都會變差，兩個都設門檻。
3. reclaim 也會製造問題：最弱一級的 FF 由 90 顆變成 680 顆，之後成為 post-route 的違規起點。查「弱 FF 從哪來」先比 reclaim 前後的網表，不要先怪 DC。

相關：[DC 面積微調](dc-evaluating-small-area-changes.md)（合成端的雜訊）、[placement draw variance and ab tests](placement-draw-variance-and-ab-tests.md)（佈局端的雜訊）
