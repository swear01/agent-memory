---
title: "SRAM CLK→Q 延遲大於週期：STA 過、0 violation，post-sim 功能卻錯"
scope: domains/eda
status: active
updated: 2026-12-28
tags: [SRAM, SDF, IOPATH, VCS, inertial-delay, post-sim]
---

# SRAM CLK→Q 延遲大於週期：STA 過、0 violation，post-sim 功能卻錯

## 症狀

- 以申報週期跑 SDF 模擬，輸出或拍數錯，但 timing violation 為 0；STA 是正的（例：+1 ps）；零延遲模擬正常。
- 原因：SDF 裡某個 SRAM 的 `IOPATH CLK Q` 最大值比週期多 1 ps，只維持一拍的 Q 脈衝被 inertial delay 取消。

## 怎麼確認

- 複製 SDF，只把那一條 IOPATH 改小到週期以下，其他不動。小於或剛好等於週期都通過，嚴格大於才失敗。
- 同時看 SRAM 內部存的 word 和 Q pin。曾只看到輸出 net 一直是 0，就判斷「寫入資料的 setup 比 library 要求更多」，差點因此加上錯的檢查門檻。實際上 word 寫對了，是 Q 的脈衝不見。

## 關卡

- 每個候選先掃 SDF：所有 SRAM 的 CLK→Q（rise、fall 都要）最大值要小於模擬實際週期，實務目標再留 10 ps。這一步只要幾秒，放在模擬之前。

## 修法

- 延遲主要來自 Q 的負載。那次是接收 flop 被擺到約 1.3 mm 外，net 電容變成正常值的十倍以上。接收 cell 的大小和 input slew 幾乎沒有影響。
- 有效：在 post-route DB 把接收 flop 往 SRAM 移、把該 net 拉直並加大間距重繞。
- 無效：在 Q pin 旁插 buffer。buffer 仍要推 1 mm 以上的線，setup 變差數十到一百多 ps。
- 在 placement 階段加 guide 能把這條 arc 壓下來，但整個 placement 會重排，等於重抽，其他路徑要重新收。

相關：[gate level sdf sim debug](gate-level-sdf-sim-debug.md)、[innovus postroute eco closing](innovus-postroute-eco-closing.md)
