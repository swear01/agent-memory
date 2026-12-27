---
title: "RTL 手放 ICG 或標準元件：保留廠商 specify 延遲時的模擬競爭"
scope: domains/eda
status: active
updated: 2026-12-28
tags: [vcs, nospecify, notimingcheck, icg, race, rtl-simulation]
---

# RTL 手放 ICG 或標準元件：保留廠商 specify 延遲時的模擬競爭

適用情境：RTL 裡直接 instantiate 標準元件（ICG、flop、輸出 cell）或 SRAM model，用廠商的 Verilog model 跑 RTL 模擬。

- 症狀：加 `+nospecify` 全過；只用 `+notimingcheck`、保留 specify 延遲就輸出全錯或跑到逾時。
- 原因：廠商 model 是單位延遲（ICG、flop CK→Q、SRAM CLK→Q 都是 1.0），RTL 暫存器是 0，被閘控的 flop 晚取樣而抓到新值。資料若來自手放 cell 或 SRAM，則和取樣同時發生，結果看事件順序。
- 放寬時脈週期救不了，因為這是同一個 edge 上的競爭。
- 有效修法：RTL 不放 ICG，改寫成有 enable 的暫存器，由合成工具插 clock gating。零延遲下功能與拍數完全相同。代價是合成網表的 SDF 模擬會有另一種競爭，見 [clock gating fanout and hold](clock-gating-fanout-and-hold.md)。
- 不划算的修法：在每條跨越的資料線補延遲元件。涉及上千個 bit，面積與關鍵路徑都受影響。
- 若驗收方的 filelist 沒有 `+nospecify`，就用對方原封不動的 filelist 驗收。自己加的選項可能把真正的競爭蓋掉。
- 只剩手放輸出 cell 時，RTL 模擬週期也不能短到接近單位延遲，否則會得到錯的字。
