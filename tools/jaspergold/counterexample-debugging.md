---
title: JasperGold 反例除錯：QuietTrace、Why 與 Relevant Inputs 各回答什麼
scope: tools/jaspergold
status: active
updated: 2026-12-28
tags: [jaspergold, formal, counterexample, quiettrace, sva]
---

# JasperGold 反例除錯

| 功能 | 回答的問題 |
|---|---|
| Add Transitive Fanin to Inputs | 從結構看，哪些輸入可能影響這個性質 |
| Visualize → QuietTrace，再按 F5（Replot） | 能否用跳動較少的輸入重現同一個失敗 |
| Why（Ctrl+W） | 這一拍的 assertion 為何失敗 |
| Add Relevant Input/Undriven Signals（Ctrl+6） | 這次失敗與哪些輸入、哪幾拍有關 |

- 先 Visualize → Clone 再開 QuietTrace，才能並排比較。`visualize {…}` 本身就會求解，Plot 只是顯示訊號。
- **紅色標記不等於失敗的必要條件。** 實測同一拍有兩個輸入都標紅，單獨改其中一個，失敗消失；改另一個，失敗照舊。
- 要找真正的條件，把反例輸入拿出來重播 RTL，一次只改一個訊號，再比對兩條軌跡最早分歧的暫存器，就能追到出錯的那一行。
- 沒完成 handshake 的 request 也可能有影響：RTL 某段若沒檢查 `ready`，就會被它改變控制狀態。