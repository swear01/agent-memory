---
title: 平行 AIG 最佳化：改了節點編號，後面的 pass 變慢、變差或每次輸出不同
scope: domains/eda
status: active
updated: 2026-12-28
tags: [AIG, CUDA, strash, rewrite, balance, topological-order, determinism]
---

## 改了某個 pass 的節點編號，後面的 pass 變慢或變差

單獨跑某個平行 pass，AND 和深度都與循序版相同；接上 rewrite、refactor、resub 後，有的電路 AND 變多，有的整條流程變慢。兩個症狀都可能來自新的編號：

- **品質。** 有的 resub 規定同層只能由編號小的換掉編號大的；同層編號打亂後，許多合法替換消失。
- **速度。** 編號把相鄰節點打散時，沿 fanin 走的迴圈會變慢；同一 warp 內的工作變得不相似時，kernel 也會變慢。

改編號時要跑完整流程，並連跑數次同一指令，不能只比單一指令。單一電路差 0.01–0.02% 多半是順序造成的漂移；大一個數量級、換編號又能穩定消除的，才當成系統性問題追。在同一小批電路上挑 tie-break 等於拿測試集調參，要用沒參與挑選的電路驗證。

重建時先合併結構相同的新節點，否則下一個 pass 只留一份，另一份的 fanout 就指向無效節點。

## 每次輸出不同

同層內容相同的節點搶同一個雜湊槽時，改成固定留最小 id。並行插入雜湊表時，發布前要有 fence，讀取端繞過 L1，否則偶爾會把同一節點建兩次。重跑 3 次相同不足以宣稱固定，曾有 10 次才出現 1 次的例子。

相關：[品質差距怎麼定位](aig-optimizer-quality-gap.md)
私人細節：用 `qmd.sh --private` 搜尋「gpu aig node order and deep graphs」。
