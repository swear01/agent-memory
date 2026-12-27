---
title: "Innovus 檢查乾淨但 macro 旁斷線或短路：pin 被當通道、GDS 超出 LEF 外框"
scope: domains/eda
status: active
updated: 2026-12-28
tags: [innovus, nanoroute, routeAllowPinAsFeedthrough, sram, icv, lvs, open, short, lef, gds]
---

適用：SRAM 等 macro 的同一支 pin 在多層金屬各有 shape，而手上只有 pin／outline 抽象的 GDS（Innovus 25.1、IC Validator black-box LVS）。

**症狀**：NanoRoute 從 pin 的 M2 進、M4 出，用 macro 的 pin 金屬接到下一顆 macro。如果 pin 各層在 macro 內沒有接通，後面的 pin 就浮接。實例：11 條 net 斷開，40 支位址／chip-enable pin 沒有任何導線回到 driver。同一份繞線衍生的所有封包都帶著這個問題。

**容易誤判**
- post-layout 模擬看不到這種斷線；black-box LVS 的「0 unmatched nets」也不能當證據。
- 數 LVS 未配對的 macro port：這個數字反映 router 用了幾種 pin shape，不是斷線數。曾把 86 對 81 誤判成失敗，為此重繞 530 條 net，反而弄壞時序。
- 「和舊版一樣」：當作基準的舊版也有同樣的斷線。

**檢查腳本（在 Innovus DB 上查：macro pin 金屬當成不導電時，每條 net 是否仍只有一個連通塊）**

- 腳本要先證明抓得到：確認配對到的 pin 數等於顆數 × signal pin 數。曾有掃描對 812 支 pin 配對到 0 支，仍印出「0 flagged」。
- DB 若已換成座標不同的 macro LEF，幾何檢查無效，要用換 LEF 之前的 DB。

**修法**
- 每一個繞線步驟（初繞、post-route、ECO）都設 `-routeAllowPinAsFeedthrough false`。
- 已完成的 layout 只重繞出問題的 net。11 條重繞後時序仍乾淨；重繞全部 530 條 macro net 則從 0 掉到 −0.142 ns，最佳化兩輪仍有 −0.053。

未驗證：macro 內部各層是否真的不通。抽象 GDS 看不出來，所以按不通處理。

# Macro 的 GDS 超出 LEF 外框：看不到的電源短路

- 症狀：Innovus 的 geometry 檢查沒有指出這類短路，但對 stream-out GDS 跑 ICV LVS，VDD、VSS 和多條訊號合成同一個 short group。
- 原因一：macro GDS 的電源環超出 LEF 外框。router 只認 LEF，會把訊號線畫過真實金屬。先直接比對兩份檔案的外框、pin 矩形和電源環，確認是否有固定位移或尺寸差。
- 修法：依每顆 macro 的實際擺放座標，用 GDS 的電源環形狀建立只擋訊號的金屬與 cut keepout，再重繞。實例中 LVS 原本報出的短路全部消失。
- 原因二：清掉後仍可能有一般訊號的 via 落在電源條帶上。內部 net 沒有頂層名稱，文字 short 報告可能不列，要看 LVS comparator 的 net 比對結果。
- 原因二的修法是只搬有問題的 via，逐網做 ECO。替全部電源條帶加防護區的試驗反而多出兩個短路。
- 估 macro 緊密排列的 die 時，用 GDS 的真實外框。實例中一個舊版圖的 pitch 比 macro 真實寬度小，macro 互相重疊，據此估出的面積無效。

相關：[icv lvs debug](icv-lvs-debug.md)
