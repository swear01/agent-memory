---
title: "Innovus 自動 ECO 迴圈：保留條件怎麼訂、為何全部被拒、假增益與撤回陷阱"
scope: domains/eda
tool: innovus
status: active
updated: 2026-12-28
tags: [innovus, eco, ecoRoute, ecoChangeCell, rollback, what-if, accept-rule]
---

自己寫的 Tcl 迴圈逐顆換 cell、重繞、量 slack，再決定保留或撤回。下列每一條都真的發生過，而且紀錄看起來正常。

## 撤回

- **撤回刪掉上一輪的 buffer，留下 open。** 新 instance 的編號每次從 0 數，撞到 DB 裡同名的舊 buffer，新增失敗，撤回卻刪了舊的。從 DB 現有的最大編號往上數，並檢查名稱是否存在。

## 量測

- **pre-route 試換 pin 的預估不可信。** 換過去再換回來，同一端點的 slack 從 +1 ps 讀成 +68 ps，實際換並繞線後是 −10 ps。先做一次「換過去再換回」的對照，讀數沒回到原值就不要用這個篩選。
- **換 cell 後 timing graph 失效，查不到路徑會被當成 0 違例。** 換完要重建 timing，並要求 `report_timing` 至少回傳一條真的路徑。
- **剛改完量到的數字比存檔重載好。** 當輪報 12 個違例，存檔、重載、重抽 RC 後是 20 個。只採計重載後的數字。
- `ecoChangeCell` 後未重抽 RC 的時序不可信：預估 +0.014 的一批，重繞抽取後是 −0.067。被換的 flop 還可能變成 unconstrained 而從報告消失。
- 評分放在 hold 修復之後，否則會因還沒修的 hold 被判退步。

## 收尾

- **全域 `ecoRoute -fix_drc` 會順手改到 clock net。** STA 和 DRC 都乾淨，但時脈比對多了一條沒申報的改動，整顆不能用。把修復範圍限定在有 marker 的 net，並用前後 DEF 比對：即使只指定四條，router 也可能另外動到幾條。
- **在寬鬆的提交週期修 hold，會毀掉較緊的實際週期。** optimizer 看到大量 setup 餘裕，把關鍵路徑起點的 flop 降到最小；提交週期全過，實際週期的 WNS 掉到 −554 ps。修 hold 只在短路徑的接收端 D 加 buffer，之後逐 instance 比對前後 netlist，再用實際週期重量。

## 保留條件

- 實體檢查只判斷「是否為 0」在起點非 0 時會出錯，要和起點比。`refinePlace` 的錯誤不要被 `catch` 吞掉。
- 時序要同時記目標 path 與全域：只看全域 WNS 會退掉好的改動，只看總缺口會讓 WNS 變差。
- 有 latch 的設計，全域 WNS 會被 time borrowing 釘在 0，另報 edge-triggered endpoint。

## 全部候選都被拒，或每步數字相同

先懷疑門檻：

- 基準本來就違反某項不相關檢查時，絕對門檻「≥ 0」會退掉全部候選。改成「不比基準差」，或先修掉既有違規。
- 反過來，餘裕很多的指標用「不得比基準差 10 ps」會擋掉有效修法，改用絕對下限。
- 印出每次拒絕的理由與各條件擋掉的數量。

## 何時停

只處理最差的約 20 個端點，違規超過約 40 條就加列、縮網表或重做 placement。

相關：[innovus in session checkpoint reload](innovus-in-session-checkpoint-reload.md)、[innovus eco legalization traps](innovus-eco-legalization-traps.md)、[innovus route drc loop spread](innovus-route-drc-loop-spread.md)
