---
title: "Innovus Tcl：不報錯卻沒生效的指令與空值"
scope: domains/eda
status: active
updated: 2026-12-28
tags: [innovus, tcl, dbGet, dont_touch, dont_use, eco]
---

# Innovus Tcl：不報錯卻沒生效的指令與空值

實測版本 Innovus 25.10（legacy UI）。共同症狀：腳本跑完、沒有 ERROR，前後數字一模一樣，很容易誤判成「這個方法沒效」。

| 寫法 | 實際情形 | 改用 |
|---|---|---|
| `setDontTouch <inst> true` | 沒有鎖住 | `dbSet [dbGet -p top.insts.name <pattern>].dontTouch true`，再讀回並數顆數 |
| `setDontUse <cell> false` | cell 仍是 dont_use，`ecoAddRepeater` 照樣全部跳過 | `set_dont_use [get_lib_cells */<cell>] false`；`restoreDesign` 後要重設 |
| `editDelete -selected` 刪一批 net 的線 | 一條都沒刪，後面的 `ecoRoute` 因此沒有重繞，各層線長不變 | 逐條 `editDelete -net <net>`，再用各層線長確認 |
| `dbGet -p <路徑>` 不給 pattern | 取不到物件 | `-p` 一定要帶 pattern |

## 量時序時的空值

- 在 `foreach_in_collection` 走訪 `report_timing -collection` 的迴圈裡再呼叫 `report_timing`，迴圈會提前結束，只拿到 1 條路徑。先把整個 collection 收進 list 再處理。
- 時序分析後又跑了 `report_timing` 和 `checkPlace`，pin 的 arrival 屬性讀出來是空的，自訂檢查因此回報「0 個有風險」。時序更新後立刻讀屬性，並檢查讀到的非空筆數。

## 判斷有沒有 checkpoint

- 25.1 的 `saveDesign` 存成目錄，`[ -f DBS/place.dat ]` 永遠不成立，腳本會以為沒有 checkpoint 而重跑。用 `-e`。

相關：[innovus postroute eco closing](innovus-postroute-eco-closing.md)、[innovus def net replace and checkpoint](innovus-def-net-replace-and-checkpoint.md)
