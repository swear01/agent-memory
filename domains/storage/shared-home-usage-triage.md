---
title: 共用 /home 空間驟減：VCS gate-level 模擬的 timing violation log 爆量
scope: domains/storage
status: active
updated: 2026-12-28
tags: [nas, nfs, disk-usage, vcs, log]
---

- 症狀：多個模擬 log 各達 TB 級，內容是重複的 `Timing violation in ...`（`$width`、`$setuphold`）。log 開頭若有 `Warning-[STASKW_RMCOF] Cannot open file`，代表 `$readmem` 沒讀到測資，結果不能用。sweep 子目錄多一層時，`../` 相對路徑會失效。
- testbench 有 cycle 上限也擋不住，因為每個 cycle 可印出數千條 violation。跑 sweep 前確認測資路徑，並用 `+no_tchk_msg` 或 `| head -c 1G` 限制 log。
