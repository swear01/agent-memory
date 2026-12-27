---
title: "Design Compiler：假的 0 violation、假違規、白跑的整批結果，以及 PrimeTime 摘要藏住違規"
scope: domains/eda
status: active
updated: 2026-12-28
tags: [design-compiler, primetime, report_timing, license, timeout, uncertainty, propagated-clock, link_library]
---

判定一次合成乾淨之前，先要求：rc=0、netlist 非空且沒有 GTECH、library 有載入、面積在合理範圍、報告裡有 path、RTL 的 checksum 正確。

## 報告顯示 0 violation，其實沒有合成結果

- **library 沒載入。** 腳本寫死的路徑只存在某一台主機時，換機器仍會跑完並印 MET，netlist 其實沒有 mapping。
- **授權中斷。** log 出現 `SCL-200`／`SCL-210` 後，DesignWare 元件可能無法 mapping：面積報告只有 GTECH 和 macro，並有 `SYNDB-30`（找不到 `DW_pricod` 實作）。出現 `SEC-12` 或 `RTDC-59`／`RTDC-90` 時，DC 可能退回較弱的功能跑完。數字都不可用，授權正常後重跑，先不要改 RTL。把這些訊息寫進 log 監看，一出現就終止。

## slack 讀錯

- `slack (VIOLATED) 0.00` 或 `-0.00`、`VIOLATED: increase significant digits` 是真的違規，只是四捨五入。解析狀態字，並用 `-significant_digits 4` 以上重印。自動流程曾因兩個起點都顯示 −0.08 而選錯下一步。
- 有多個 path group 時，WNS 要取所有 group 的最小值，不能只看報告第一筆。別人或子 agent 回報的「0.00 met」也要這樣重算。
- 有 `-retime` 時違規端點會改名成 `R_*`，分類路徑要看起點。
- mapping 完成前進度表上的 cost／slack 是中間值，不能當 STA。

## 殘留的 uncertainty 造成假違規

編譯前對 RTL 暫存器 pin 加嚴的 `set_clock_uncertainty` 會跟著搬到 mapped cell 的 clock pin。編譯後用舊 pin 名還原無效，報告便多出約 −0.01 ns 的違規，寫出的 ddc 也帶著加嚴值。在 mapped netlist 上對實際 clock pin 重設成正式值，再重新 `report_constraint`。

## 整批結果都是大負 slack，而且彼此一樣

- 流程字串沒有送進 tcl。佇列腳本用 `sed` 把 tcl 塞進模板，字串裡的 `/`、`&`、反斜線沒跳脫，`sed` 靜默失敗，只跑了預設的 `compile`。
- 反過來，單一結果差得離譜時不要先假設「這次 run 壞了」。換一個週期重跑，仍一樣差就是 RTL 造成的。

## PrimeTime 摘要與 power

- **摘要只取前幾行，藏住了違規。** 腳本先印 hold、再印 setup，摘要只留前幾行 slack，看到的全是 hold，連續幾版誤報「全部 MET」。三種檢查分開輸出，各自計數 `VIOLATED`。
- **PT 算出的 power 偏低**：`link_library` 漏了 `*`，部分階層的功耗沒算進去。加上 `*` 重跑。

相關：[逼近最小週期](dc-period-sweep-nonmonotonic.md)、[design compiler elaboration and run pitfalls](design-compiler-elaboration-and-run-pitfalls.md)、[signoff script false pass](signoff-script-false-pass.md)、[gate level sdf sim debug sta mismatch](gate-level-sdf-sim-debug-sta-mismatch.md)
