---
title: "compile_ultra -retime 下改 pipeline、加法樹與暫存器：哪些 RTL 改法常失敗"
scope: domains/eda
status: active
updated: 2026-12-28
tags: [design-compiler, retime, pipeline, adder-tree, carry-save, fanout, area]
---

# compile_ultra -retime 下改 RTL

背景：乘加陣列加 SRAM 一類的設計，週期已接近 SRAM 極限。時序剛好收在 0 時，省 flop 常常反而變大。動手前先查那級暫存器後面的路徑 slack，接近 0 就不要拆。

## 失敗的做法

- **拿掉看似純複製的 pipeline 級，或合併兩級讓 retime 自己切。** 多種版本在每個週期都差幾乎固定的 0.1–0.4 ns，合併的差 0.5–1.1 ns。例外是後面餘裕很大的那一級，但也沒有明顯省面積。
- **刪 flop 改成組合線。** retime 會在長路徑補回來，有時更多。拿掉加法器前的一級 mux 暫存器：flop −12k µm²，組合邏輯 +44k，WNS −0.26。
- **在 RTL 加 FF 切長路徑。** 行為式 FF 會被 retime 搬走、複製，切點不會留在原位，合成後變大而最差 path 沒換。整段固定不讓搬，setup 直接掉到 −0.36 到 −0.89 ns。
- **把判斷式的結果改成暫存，** 可能讓加法、比較、mux 和除法全擠進它前面的同一拍，WNS 由 −0.03 變 −0.83。先看新暫存器 D 端的完整路徑。
- **寫成一棵平的大加法樹，後面放幾級空暫存器。** 加幾級 slack 都一樣，retime 沒有在樹中間插暫存器。要自己在 RTL 切開。
- **stage 之間改存 carry-save。** 跨暫存器的寬度加倍，flop 增加超過省下的加法器。
- **把累加回授併進多運算元加法。** 單拍迴圈不能 retime，曾差 1.33 ns，放寬週期也差一樣多。先把其他運算元加好存一級，回授只留兩個運算元。
- **省一拍的改法多一級 mux 進最緊的 cone，或把輸入／輸出邊界的邏輯併進同一拍。** 通常整體變差。從輸入 pin 省拍前先扣掉 input delay。
- **複製暫存器降低 fanout。** 關掉 `compile_enable_register_merging`（或固定名稱並設 `size_only`）保留副本後通常更大；不關會被 `OPT-1215` 合併，合成後要數顆數。先用 false path 探針看該 fanout 值多少；有一次完全放掉只省 0.2k。
- **對載入後不變的設定暫存器下 `set_false_path` 或 multicycle。** false path 全部違規，multicycle 面積多約 3%。推測是被下例外的暫存器不再參與 retime。

## 有效的做法

- **輸入埠和 SRAM 輸出先進暫存器。** 從 input port 出發的路徑不能 retime，DC 只能放大 cell。
- **每個 pattern 只設一次的設定值，先解碼並存成專用暫存器**，不要從設定暫存器直接組合接進加法器。
- **整塊刪掉重複的緩衝區**，並重排資料時間，讓它不落在關鍵路徑前面。
- **先拆開最差路徑那一級的邏輯，再加級。** 曾大幅改善；週期接近 SRAM 下限後再加就只多面積。
- **輸出 port 或 macro 邊界違規，** 先看起點是不是被 retime 搬進加法器中間的 flop。釘住這類邊界暫存器，但不保證能過。

## flop 型別影響關鍵路徑

- RTL 寫 `if (rst) q <= 0`，DC 可能選內建同步清除的 FF，CK→Q 可能明顯較慢。起點要快時，把清除併進 D 端邏輯並固定用一般 FF。只固定少數幾顆，之後核對 [retime 是否還有效](dc-hand-instantiated-arithmetic-and-retime.md)。
- 接 SRAM 輸出的暫存器拿掉 reset 不一定較快，有一例差 0.1–0.2 ns。用該邊緣的實際抵達時間和 slew，把 library 裡各型 flop 的 setup 查一遍再挑；換型別後重驗 reset 與 gate sim。

怎麼判斷結果是真的見 [DC 面積微調](dc-evaluating-small-area-changes.md)。
