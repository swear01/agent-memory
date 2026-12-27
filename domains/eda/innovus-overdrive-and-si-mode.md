---
title: "Innovus 高密度收斂：全程用較緊的週期最佳化，SI 模式與 signoff 一致"
scope: domains/eda
tool: innovus
status: active
updated: 2026-12-28
tags: [innovus, optDesign, SIAware, setDelayCalMode, overdrive, utilization]
---

情境：Innovus 25.10、130 nm、多顆 SRAM macro、std cell 使用率約 0.86–0.92，post-route 後仍有數十條 reg2reg 差 10–40 ps。

## place、CTS、opt 都用比目標更緊的週期

- 只在最後用 ECO 收尾，常停在 5–50 條違規。改成 place／CTS／opt 用比目標短約 20 ps 的週期，closing 用短 10 ps 的週期，最後用目標週期重算。同一份網表就從收不起來變成零違規，代價約 std cell 面積的 0.6%。
- 列數更少、密度更高時要再緊一點：少兩列的版本短 40 ps 剩 2 條違規，短 20 ps 剩 16 條。
- closing 在較緊週期停在 0 附近時不必收到零。從最佳 checkpoint 換回目標週期重算，常常已經乾淨。
- 只改 clock period，其他約束不動。換週期時 I/O latency 可能被清掉，見 [innovus restored db constraints](innovus-restored-db-constraints.md)。
- 有空位的設計相反：目標過緊只會換來用不到的餘裕和較大的面積，見 [innovus floorplan cts pitfalls sampling](innovus-floorplan-cts-pitfalls-sampling.md)。
- 已收斂的 DB 直接縮週期再跑自動最佳化，曾連原週期也弄壞。先存檔。

## post-route opt 每輪更差：SI 設定和 signoff 不同

- signoff 採 SI-off、opt 預設開 crosstalk 時，同一個 route DB（都以 SI-off 重算）：預設 −0.127 ns，opt 前設 `setDelayCalMode -SIAware false` 後 −0.065 ns。signoff 要算 SI 時相反，從繞線起就要全程開，見 [innovus si aware signoff](innovus-si-aware-signoff.md)。
- 最差路徑有結構問題（例如輸出 flop 太弱）時，關 SI 沒有用，要先解決它。

## 沒有幫助的手段

congestion effort high、auto channel blockage、只用 timing-driven 繞線（DRC 從 4 變成一千多）、關掉 post-route useful skew，都沒有改善或更差。

相關：[innovus postroute eco closing](innovus-postroute-eco-closing.md)、[innovus route drc loop spread](innovus-route-drc-loop-spread.md)
