---
title: "Innovus 25.1：在同一個 session 內反覆存檔、還原 checkpoint 的陷阱"
scope: domains/eda
tool: innovus
status: active
updated: 2026-12-28
tags: [innovus, saveDesign, restoreDesign, freeDesign, segfault, ECO]
---

適用情境：post-route ECO 迴圈「保留就存檔、拒絕就還原」。不要反向改回再重繞：回不到原本的繞線，每次漂約 4 ps。還原的 WNS、TNS、違例數和存檔時完全相同。

## 先 `freeDesign` 後還原仍失敗的兩個原因

1. **路徑錯。** `saveDesign DBS/x.dat` 寫出小的指標檔 `DBS/x.dat`，真正的資料庫在目錄 `DBS/x.dat.dat`。同 session 的 `restoreDesign` 要指向後者。存檔時不帶 `.dat` 可避免混淆。
2. **覆寫舊 checkpoint。** 還原後，記憶體中的 design 仍指向該 checkpoint 內的 library。先刪舊的再存，新 checkpoint 會缺 library，下一次還原找不到 `libs/mmmc/*.lib`。每次存到新編號，整輪結束前都不要刪。

`libs/` 可能是絕對 symlink。清掉來源目錄前，先確認沒有後來的 checkpoint 連進去。

## 迴圈跑完，匯出時 segfault

- 多次還原後常在最後匯出時 segfault，多數在約 20–25 次之後，也有約 5 次就當的。限制步數只能降低機率。
- 用新 process 從最後一個 checkpoint 接手時，不能直接匯出：它可能帶著迴圈用的較緊週期，也還沒補 filler、修 DRC。用原本的 ECO 腳本關掉所有改動步驟，只跑收尾段（還原 signoff 約束、修 DRC、補 filler、檢查、匯出）。
- 之後的 clock 差異稽核要同時讀迴圈和收尾兩份 log，否則已宣告的改動會被當成未宣告。

## 腳本小坑

- CTS 產生的 cell 是 `fixed`，`ecoChangeCell` 會直接跳過。先用 `dbSet` 把 `pStatus` 改成 `placed`，改完讀回 master 名稱。

相關：[innovus postroute skew eco loop](innovus-postroute-skew-eco-loop.md)、[innovus eco script rollback traps](innovus-eco-script-rollback-traps.md)、[innovus def net replace and checkpoint](innovus-def-net-replace-and-checkpoint.md)
