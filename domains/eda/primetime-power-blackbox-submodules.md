---
title: "PrimeTime 功耗：保留 hierarchy 後功耗減半（link_library 缺 *）、FSDB 讀取檢查、多個 PT 同目錄卡死"
scope: domains/eda
status: active
updated: 2026-12-28
tags: [primetime, power, link_library, black-box, hierarchy, clock-gating, fsdb, PTE-066]
---

## 用 FSDB 算功耗

- VCS 和 Verdi 2026.03 用 `-debug_access+all` 加 `VERDI_HOME` 自動載入 PLI；舊的 `-P novas.tab pli.a` 會被拒絕。
- `read_fsdb` 用絕對路徑。time_based 模式讀到 header 不代表讀完事件。
- 跑完 `update_power`、`report_power` 後，確認沒有退回 regular power analysis，並留意 PTE-066 和 PTE-003 警告。
- PT 算完卻不結束，或 `primetime_px.fsdb` 長到幾十 GB：多個 PT 在同一目錄平行跑，寫同名檔。各用自己的工作目錄。

## 保留 hierarchy 後功耗「減半」是假的

- 症狀：保留子模組的 netlist 功耗只有攤平版的一半左右；link 時有大量 error 或 black box 訊息。
- 原因：`.synopsys_pt.setup` 的 `link_library` 只寫了 `.db`，前面沒有 `*`。`*` 代表已讀進記憶體的設計，少了它，PT 把 netlist 裡所有子模組當 black box，不計功耗。
- 受影響的不只自己寫的模組，還有 DC 包 ICG 的 wrapper（`SNPS_CLOCK_GATE_*`）。實測一個設計的 ICG 約占真實功耗 28%，在原設定下完全看不到。
- 修法：`set link_library "* <library>.db"`。加上後，攤平版多約 35%，保留 hierarchy 的變成約 2.5 倍，而且後者其實比攤平差。
- 評分或比較流程若固定用缺 `*` 的設定，兩個數字分開報告，並說明差異來源。不要把邏輯藏進子模組換取較低的數字。

## 分組加總的錯誤

- 名稱含 `[...]` 的 pattern 可能什麼都沒匹配，暫存器全掉進「其他」。先印每組的 cell 數。

相關：[old eda binaries on new glibc](old-eda-binaries-on-new-glibc.md)、[clock gating fanout and hold](clock-gating-fanout-and-hold.md)
