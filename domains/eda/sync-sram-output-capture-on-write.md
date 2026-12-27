---
title: "同步 SRAM 輸出直接接 FF：寫入週期也會造成 setup 違規"
scope: domains/eda
status: active
updated: 2026-12-28
tags: [sram, write-through, sdf, setup, clock-gating]
---

適用情境：SRAM 的 Q 直接接到每拍都取樣的 FF，週期壓到很緊，SDF 模擬在這些 FF 上報大量 setup 違規。

## 原因

這類 SRAM 在寫入時 Q 也會變（write-through），邏輯閒置時也可能照樣在讀。FF 每拍都取樣，就在沒人要用資料的週期違規。

先分類再修：把每個違規事件對回觸發它的 SRAM 指令（CK 時間＋該拍 SDF 的 clock→Q＋線延遲，應該精確吻合）。一例 4,611 個事件：寫入 2,743、邏輯上閒置的讀取 1,861、有效讀取 7 個且位址都是 X。沒有一個是已知資料的真讀取失敗。

## 試過的修法

| 修法 | 結果 |
|---|---|
| 佈線後在 D 前插 mux 或 AND 做讀取限定 | 事件歸零，但最差路徑從 −62 掉到 −429 ps（mux）；只加一顆閘也要賠 100 ps 以上 |
| 只搬擷取 FF | 事件大減，但最差路徑變差，FF 的時脈也晚了 15–19 ps |
| 逐腳 placement 引導 | 被引導的那顆變近，另一顆被推遠，整體更差 |
| 加寬或換層繞 Q 線 | 直連的線只有 0–2 ps，幾乎沒用 |
| 放大並移近 D 前原本就有的 buffer | 有效，那兩顆的 1,201 個事件全消；只適用於原本就有 buffer 的 FF |
| 換成帶非同步 set/reset 的 FF | 放寬週期會過，實際週期下 reset 後違規，見 [gate level sdf sim debug](gate-level-sdf-sim-debug.md) |
| RTL：只對出事的那幾個 bit 改成讀取才擷取 | 那幾個 bit 乾淨，但換一次佈局就換別的 bit 出事 |
| RTL：全部 bank 用讀取致能的 clock gate | 合成全過、Q→D 仍直連；CTS 後擷取 FF 的時脈中位數晚約 180 ps，資料路徑也變慢，TNS 從 −1～−3 惡化到 −26～−30 ns |

## 做 RTL 修法時的陷阱

- 致能不能用 chip enable：它在寫入時也有效。要用「發出讀取」的暫存訊號。
- 手動 instantiate 的 FF 會漏在 clock gate 外，合成後逐顆數。
- 原設計可能真的用到寫入時穿透出來的值。改成只在讀取時擷取後，要逐拍比對內部被使用的值，只補會被用到的那幾個 bank 的 write forwarding。全部補會多出不少資料邏輯。見 [rtl refactor internal decision equivalence](rtl-refactor-internal-decision-equivalence.md)。
- 讀取限定只消除模擬事件。Q→D 在 STA 仍是一條要過的路徑。

未驗證：把讀取限定擴到所有 bit，再於 CTS **前**給擷取 FF 較晚的目標時脈（先量下游路徑吃得下多少）。紀錄結束時還沒有佈線結果。
