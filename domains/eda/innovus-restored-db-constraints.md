---
title: "Innovus 約束跑掉：restore 後 latency 被清掉、舊約束跟著 DB 回來"
scope: domains/eda
status: active
updated: 2026-12-28
tool: innovus
tags: [innovus, restoreDesign, SDC, create_clock, analysis-view, optDesign, TCLCMD-1048, ECO]
---

restoreDesign 後的 post-route DB 不要重新 load 或 re-propagate constraints。

## 改約束時會丟掉的東西

- `update_constraint_mode -sdc_files ...`、單獨的 `set_propagated_clock [all_clocks]` 與重新 `create_clock`，都可能清掉 CTS 時 CCOpt 設定的 I/O latency。之後 in2reg 與 reg2out path 假性變差約 0.5 ns（位於 `default` path group），reg2reg 仍正確。
- 只改 uncertainty：`set_interactive_constraint_modes [all_constraint_modes -active]; set_clock_uncertainty -hold 0.1 [get_clocks clk]; set_interactive_constraint_modes {}`。
- 必須換週期時，先記下 rise／fall 的 source latency 與 uncertainty，換完設回，並用原週期跑一次對照，和原報告一致才採信。
- 不在 interactive constraint mode 時，`reset_path_exception`、`set_clock_uncertainty` 會報 `TCLCMD-1048`，script 可能中止。用上面同樣的包法，並印出受影響的 pin 數。

## 暫時約束會存進 DB

- 流程中加過的 `set_clock_uncertainty`、`set_clock_latency`、自訂 path group 會寫進 DB，每次 restore 都回來。拿掉腳本那行沒有用。從別的 run 接手的 DB 也會帶著祖先的約束，自己的 log 完全看不到。
- 規則限制可改的約束時，在最終 `.dat` 內的 SDC 數這類行數。清除：restore 後以 interactive constraint mode 移除、重新 `saveDesign`，再確認存出的 SDC 是 0 行。
- 稽核仍有盲點：在額外約束下跑過最佳化、之後拿掉再存檔，DB 裡看不出來。要連同整條 run 的腳本歷史一起查。

## 手改 DB 目錄

手改 `viewDefinition.tcl` 等檔案後，restore 會拒絕載入。`set restore_db_file_check 0` 可放行，只用在實驗副本。

## 量測後忘了還原的其他狀態

- 報告用 helper 為了看更短週期，會 `create_clock`、把 uncertainty 與 latency 設 0、切換 hold view。沒還原時，後面的 optDesign 在錯的約束與 corner 下跑，hold 換回正確 view 餘裕差約 100 ps。這種量測放到另一個 process，不存檔；optDesign 前讀回 period、uncertainty、propagated 狀態與 setup／hold 的 active view，不符就中止。
- 暫時改過 `setupTargetSlack` 之類的最佳化目標，也要在存 DB 前清回原值。

相關：[innovus postroute eco closing](innovus-postroute-eco-closing.md)、[innovus eco script rollback traps](innovus-eco-script-rollback-traps.md)
