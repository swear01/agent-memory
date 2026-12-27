---
title: "JasperGold 證兩版 RTL 等價：SEC 自動黑箱乘法器的假反例與 miter 寫法"
scope: tools/jaspergold
status: active
updated: 2026-12-28
tags: [jaspergold, sec, equivalence, blackbox, multiplier, miter]
---

小改 RTL 後，要證新舊兩版在 testbench 協定下輸出逐拍相同。實測 Jasper 2025.03。

## SEC 有反例，手寫 miter 卻沒有

- 原因（從兩個環境的差異推得，改完後反例消失）：SEC 的 `elaborate` 預設把小乘法器也黑箱。黑箱輸出沒有「乘積高位 ≤ 被乘數」這個事實，一版保留進位、另一版丟掉，就出現實際不可能的差異。
- 修法：SEC 的 `elaborate` 也加 `-bbox_mul 64`，讓小乘法器保留。該模式會變難，可能只得到有界結果。
- 補上兩邊暫存器的初值對應、加寬度假設，都沒有消掉這個反例。

## 讓證明收斂

- 逐條引理卡在一百多拍時，先試 SEC。有一組比對的 FPV 只到約 163 拍有界，SEC 證到無界。
- 依運作模式拆開證。沒有大乘法器的模式約 20 秒就完成，難的模式才需要不變式。

## 常見的假反例

- 某模式不會用到的暫存器，兩版本來就可以不同。輔助等式要加模式條件。
- 輔助等式接錯訊號也會在第 1 拍失敗。深度 1 的反例先查證明腳本。

一般反例除錯見 [JasperGold 反例除錯](counterexample-debugging.md)。

私人細節：用 `qmd.sh --private` 搜尋「rtl equivalence sec and miter」。
