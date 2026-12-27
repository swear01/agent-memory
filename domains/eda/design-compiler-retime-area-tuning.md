---
title: "Design Compiler 壓面積的流程選項：哪些有用、哪些會被忽略"
scope: domains/eda
status: active
updated: 2026-12-28
tags: [design-compiler, compile_ultra, optimize_netlist, OPT-1341, retime, PPA]
---

# Design Compiler 壓面積的流程選項

版本 DC 2026.03，流程是 `compile_ultra -retime` 後接多輪 `-incremental -retime`。數字只對實測的設計成立，每個 base 都要重量；合成面積還要看 [佈局後留不留得住](dc-area-vs-placed-area.md)。

## 面積一字不差時，先懷疑選項沒生效

- `-area_high_effort_script`、`-timing_high_effort_script` 只為相容保留，會被忽略；log 有 `OPT-1341`。改用 `optimize_netlist -area`。
- `compile -area_effort high`、`set_resource_allocation area_only` 跑出的面積也完全相同。
- 收斂後再加減一兩輪 incremental、延後一兩輪解除 `dont_retime`，結果相同。結果主要由第一次 compile 的條件決定：週期、釘住哪些 flop、RTL。

## 可以試

- **最後一次 `compile_ultra` 之後加 `optimize_netlist -area`。** 合成面積省 0.7–2.4%，但有一案擺放後和原版幾乎一樣。它可能新增 ICG 相關的 hold race 和清不掉的 X，每份 netlist 都要照 [佈局前的網表檢查](dc-netlist-selection-for-layout.md) 重驗。
- **先小後快。** 第一次 compile 用 `set_dp_smartgen_options -optimize_for area`，再切 `area,speed` 跑 incremental retime。12 輪收不回 timing，24 輪可以。
- **`set_dont_use` 高速 flop 與高速 full adder**，配較長週期，面積×週期小贏約 2%。繼續禁更多大 cell，多半 timing 不過或面積變大。逐類試，不要整批禁。
- **合成後原地把最小驅動換成更小的低功耗版**可小贏；在最後一輪面積最佳化之後再換一次，setup 掉到約 −1 ns。
- **`dcnxt_shell` 與 `dc_shell` 都試**，哪個較好隨 RTL 而變。
- `set_critical_range`：slack 好 0.01–0.04 ns，面積多約 0.6–1.4%，只適合差一點點收斂時用。

## 規則限制

- `-gate_clock` 會插入 latch 型 clock-gating cell，規格禁 latch 時不能用；能用時要過 [gate sim](clock-gating-fanout-and-hold.md)。

RTL 層面的改法見 [retime 下改 RTL](dc-retime-datapath-pitfalls.md)。
私人細節：用 `qmd.sh --private` 搜尋「design compiler retime area tuning」。
