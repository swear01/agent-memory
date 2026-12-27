---
title: "SDF 模擬「0 個 timing violation」可能是假的：先證明 FF 真的有時脈、真的抓到資料"
scope: domains/eda
status: active
updated: 2026-12-28
tags: [sdf, gate-sim, notifier, x-propagation, negative-control]
---

適用情境：用帶 SDF 的 post-APR 模擬數某一群 FF 的 setup/hold 事件，拿「0 個」當作修好的證據。

## 症狀

- 同一份 routed 設計，224 個 SRAM 擷取 FF 在短視窗模擬中報 0 個違規，被當成第一個乾淨的版本。修掉上游一個 clock gate 致能的違規後，同一群 FF 立刻冒出 4,611 個違規。
- 另外兩個版本也報 0 或只有幾十個，但多數或全部 FF 從頭到尾沒有一次已知的 0→1 時脈邊緣。

## 原因

上游 clock gate 的致能變成 X，下游時脈跟著是 X，timing check 不會正常觸發。D 一直是 X 時也一樣，沒有真正檢查到資料。愈差的設計反而可能看起來愈乾淨。

## 判定規則

除了 0 違規，還要兩項都成立才算過：

1. 每個目標 FF 都有已知的 0→1 CK 邊緣。
2. 每個目標 FF 至少一次在有效讀取時抓到已知值。

正對照：同一網表用放寬的週期跑，監看程式應回報全部 FF 都有有效擷取。這樣才知道監看程式本身沒壞。

## 0 輸出時找主因

- 最早出現的 X 不一定是主因。逐群只關一組 FF 的 notifier 做 A/B：一例中最早變 X 的是一顆 reset 複本，關掉它沒有任何恢復；關掉稍後的一個 clock gate hold 違規，才恢復了數千次寫入。
- 關 notifier 只供診斷，不能算驗收。全關後仍 0 輸出也**不能**推論是結構問題：太晚到的資料照樣抓錯。只放寬週期、timing check 全開就能跑完且拍數正確，才是時序問題。

相關：[gate level sdf sim debug](gate-level-sdf-sim-debug.md)、[sync sram output capture on write](sync-sram-output-capture-on-write.md)、[gate level sdf sim debug sta mismatch](gate-level-sdf-sim-debug-sta-mismatch.md)
