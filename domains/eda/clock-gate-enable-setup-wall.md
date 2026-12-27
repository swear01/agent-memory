---
title: clock gate enable 的 setup：合成看不到、CTS 後才失敗，先改 RTL
scope: domains/eda
status: active
updated: 2026-12-28
tags: [clock-gating, ICG, enable, setup, CTS, slackAdjustment, SDF]
---

## 為什麼會成為瓶頸

CTS 後 ICG 的時脈比一般 flop 早約 350–750 ps（各案不同），合成用理想時脈看不到。例中線延遲只有 4–12 ps，換擺放位置幫助很小，主因是 enable 前面的邏輯。

只要小幅違反（例中 −14 ps），SDF 模擬裡 gated clock 就變 X，之後整顆設計沒有輸出，並噴出上萬筆 timing check。看到這種現象先查 ICG enable 的 slack。

## 合成階段先處理

- 合成後列出每個 clock gate 的 enable slack，和預期的提早量比較。
- 編譯期間對 enable 腳暫時加較嚴的 `set_max_delay`，出最終報告前移除。實例最差 enable slack 由 +0.301 變 +0.646 ns，面積幾乎不變。log 要能證明每條限制只變嚴、而且已移除；有繳交規則時先查是否允許。

## 有效的 RTL 改法

- 提早一拍算好 enable 並存進 flop，讓 flop 直接驅動 ICG 的 E。改過的 gate 變成 +135 ps。
- 佈局後為負的 gate 要一起改；只改最差的一個，WNS 只進步 11 ps。但不要預先把所有 enable 都改掉：一次改七組的版本面積多約 1.9%，最後整包放棄。
- enable 來源扇出大時，另用一份複本專門驅動。
- 用行為式寫法，不要例化 flop，否則可能破壞 retiming，見 [手寫 cell 與 retime](dc-hand-instantiated-arithmetic-and-retime.md)。
- 自動插的 ICG 會依功能推出 hold 條件，`q <= en ? d : q` 裡的慢訊號會回到 enable。讓 hold 來源改讀前一拍的副本，工具就認不出 hold；要驗證走 hold 時副本等於原值。

## 效果差或有代價的做法

- path group 權重 5→12：在相同 placement 下 74 個端點完全沒變。
- 逐批放大資料路徑的 cell：沒有效果。
- `slackAdjustment` −20 到 −60 ps：enable 改善 16–48 ps，但 reg-to-reg 有一次變差 44–62 ps，也可能把輸出 flop 的時脈推晚。**這是暫時設定，產生最終時序報告與 SDF 前必須歸零。**
- 限制 ICG 只用小尺寸：−64 變 −110 ps。
- 大量複製 ICG（74→651）：964 顆 cell 無法合法化，reg-to-reg 壞到 −3 ns。
- 用 OR 閘做 clock gating：合成面積省約 3%，放寬週期的 gate sim 也過。但 enable 只有半個週期可用，CTS 後檢查由 −0.013 掉到 −0.640 ns，佈局最佳化只救回到 −0.43 ns。週期寬、enable 早到時才適用，見 [OR 型 clock gate](or-style-clock-gating.md)。

合成網表本身的 gate sim 問題見 [clock gating 的 fanout 與 hold](clock-gating-fanout-and-hold.md)。
