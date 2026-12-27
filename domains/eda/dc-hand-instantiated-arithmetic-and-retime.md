---
title: "RTL 手寫例化 cell 遇上 compile_ultra -retime：被拆掉，或讓 retime 失效"
scope: domains/eda
status: active
updated: 2026-12-28
tags: [design-compiler, compile_ultra, retime, set_size_only, set_dont_retime, carry-save, dont_touch]
---

# 手寫例化 cell 遇上 compile_ultra -retime

同一設計內的實測，數字只供判斷量級。

## 手寫加法器比讓工具自己做還大

- 原因：compile 先把已對映的 cell 還原成邏輯再重組。約 1,500 顆手寫 full adder 只剩不到 100 顆，其餘變成大量 NAND、XOR。寫成 `+` 時加法留在 DesignWare 區塊裡，反而省。
- 查法：從 netlist 或 DDC 依 ref name 數 cell，和 RTL 例化數比對。
- 有效：第一次 compile 前下 `set_size_only`，工具只能換尺寸。鎖住後接線幾乎決定結果：依真實 cell 的 pin 延遲和實際抵達時間接腳，不要只數層數。
- 沒有鎖定、也沒照抵達時間排的手寫 carry-save 樹，不如用 `+`。

小測試台省約 22%，放進完整設計只剩一點：時序壓力讓 retime 把切割暫存器搬進加法樹，換成很多高驅動 flop。切割暫存器全部鎖住會嚴重違規；有效的是只對**第一級**限制尺寸且不 retime，其餘放開。

## 手寫例化 flop 會讓 retime 失效

症狀：功能等價、面積還變小，時序卻突然差 0.5–1 ns，連沒改過的舊路徑也慢。被固定的 flop 不能搬，也會擋住鄰近邏輯。

| 版本 | 固定 flop | 被 retime 的 flop | 第一次 incremental 前 WNS | 最後 WNS |
|---|---|---|---|---|
| 基準 | 37 | 323 | −0.38 | +0.03 |
| 加手寫 flop（含 65 顆 scan flop 當 enable flop） | 205 | 2 | −1.11 | −0.89 |
| 拿掉那 65 顆 | 140 | 276 | −0.64 | −0.134 |
| 全部改回行為式 | 37 | 354 | −0.42 | +0.01 |

- 另一版只多固定 40 顆 SRAM 位址 flop，被 retime 的就由 702 掉到 111。位置比數量重要。
- log 的 `-retime` 次數與 `OPT-1210` 訊息，好壞版本完全一樣，沒有「已跳過」的訊息。
- 暫存 enable、複製 flop 都用行為式 `if (enable)` 寫；需要保留的複本再個別處理。
- 每次合成後數固定 flop 數，以及名稱帶 `R_*` 的 flop 數。後者比基準少一個數量級就先查這裡。但數量正常不代表會過。

## 相鄰週期有的過、有的突然差 0.1–0.4 ns

- retime 落進壞的局部解。特徵：失敗的終點每次都是同一兩顆暫存器，前兩三輪就停住，後面幾十輪 incremental 都救不回來，面積還特別小。
- 有效：只在**第一次** compile 對那兩顆下 `set_dont_retime`，之後馬上放開。原本約一半的 run 會落進去，改後 12 個都過。整個流程或整排都鎖住也能避開，但面積較大。
- 改 RTL 猜原因試了幾版都沒用，先改流程。

## 鎖定有沒有生效

`set_dont_retime`、`set_size_only` 包在 `catch` 裡時，名稱沒對上也不會報錯。印出抓到的 cell 數，並在最終 netlist 數該型號。

相關：[retime 下改 RTL](dc-retime-datapath-pitfalls.md)、[design compiler retime area tuning](design-compiler-retime-area-tuning.md)
