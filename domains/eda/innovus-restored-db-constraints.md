---
title: "Innovus restoreDesign 後的 post-route DB 不要重新載入約束"
scope: domains/eda
status: active
created: 2026-12-22
updated: 2026-12-22
tool: innovus
tags: [innovus, restoreDesign, SDC, ECO]
---

restoreDesign 後的 post-route DB 不要重新 load 或 re-propagate constraints。

- `update_constraint_mode -sdc_files ...` 與單獨的 `set_propagated_clock [all_clocks]` 都會清掉 CTS 時 CCOpt 設定的 I/O latency。之後所有 in2reg 與 reg2out path 會約 −0.5 ns 的 setup 與 hold（位於 `default` path group），reg2reg 仍正確。
- 要在 uncertainty 變更下重新計時時，只改該值：`set_interactive_constraint_modes [all_constraint_modes -active]; set_clock_uncertainty -hold 0.1 [get_clocks clk]; set_interactive_constraint_modes {}`。
- restored DB 上的 `reset_path_exception` 需要 interactive constraint mode，否則報 TCLCMD-1048。做法：`set_interactive_constraint_modes [all_constraint_modes -active]; reset_path_exception; set_interactive_constraint_modes {}`。
- 單一 path 的 setup ECO：把失敗的 output flop 升級成 HQ flop，可能把 miss 移到 D pin（setup 變大）。同 family 提升 drive（DFFQX2 -> DFFQX4），並 upsize D 側的高 fanout driver，可把 −0.006 的 miss 收到 0.000。

相關：[[innovus-postroute-eco-closing]]
