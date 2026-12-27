---
title: 合成網表進佈局前的檢查：開機 X、clock gate 時序與自我回授
scope: domains/eda
status: active
updated: 2026-12-28
tags: [design-compiler, netlist, reset-X, Formality, retime, gate-sim, clock-gating]
---

合成 0 violation、等價檢查過、公開圖樣過，仍不代表網表能用。同一份 RTL 換一次合成，下面的問題就可能出現或消失，所以**每份網表都要重查**；佈局工具也會改寫邏輯，最終網表再查一次。

## 未知值：等價檢查看不出來

- 症狀：RTL 全過，gate sim 卻不輸出。沒有 reset 的暫存器開機時是 X，合成多一道最佳化後，X 走得到讀取位址或狀態機。實例：面積最佳化版通過等價檢查與 6 組圖樣，加了啟動測試後 30 次有 20 次沒有輸出。
- 合成也會把 reset 做成「某訊號或它的反相」，或新增 `x/~x` 自我回授（正反相都接回同一顆 FF 的 AOI/OA 閘），四態模擬清不掉 X。
- 查法：
  1. 把沒有 reset 的暫存器強制設成 X 或隨機值，當成啟動測試。
  2. 靜態檢查：reset 有效、其他輸入為 X 時，每顆該重置的正反器 D 是否為已知值。檢查工具先用故意放進去的錯驗過。
  3. 稽核「輸出接回自己 D」的自我迴圈。
- 修法：合成時保留同步 reset 結構，之後這種錯沒有再出現；或在 RTL 給那些暫存器起始值。小量自我回授可用真值表相同的單顆 mux 取代。改完重看面積：為擋 X 加的一個閘曾讓一塊暫存器陣列由 30k 變 59k µm²，把閘移到暫存器前面才恢復。

## 時序

- clock gate enable 在 CTS 後會少數百 ps，合成就要留餘量，見 [enable 的 setup](clock-gate-enable-setup-wall.md)。
- 「未閘控到閘控」的 hold 要用包含 ICG 實際延遲的時序列出。整份 netlist 只有一條 −0.088 ns，6 組 SDF 模擬就有 4 組失敗，見 [clock gating 的 hold](clock-gating-fanout-and-hold.md)。
- SRAM 旁的 flop 前面加的邏輯，合成放寬週期時看不出問題，第一次 post-route 卻是 −190 到 −238 ps。改 RTL 時就先查這類端點。

## 換網表時

- 不能用 cell 名稱把新 netlist 套進舊 DB：每次合成都會重編組合邏輯的名稱，等於換掉幾乎全部邏輯。小差異要在舊 netlist 上加同樣的邏輯修改。
- 不要用 Conformal ECO 或 Formality ECO 把 RTL 差異補進 retime 過的 netlist，原因與替代做法見 [retimed 網表的功能性 ECO](eco-proof-vacuity-and-scope.md)。

面積怎麼比見 [DC 面積與 placed 面積](dc-area-vs-placed-area.md)。相關：[gate sim after dc pitfalls](gate-sim-after-dc-pitfalls.md)、[gate level sdf sim debug](gate-level-sdf-sim-debug.md)
