---
title: rIC3 沒有結論：1.5.2 portfolio 不遵守 --time-limit，--cex 到上限時 panic
scope: tools/ric3
tool: rIC3
status: active
created: 2026-10-22
updated: 2026-12-28
tags: [ric3, portfolio, timeout, benchmarking]
---

# rIC3 1.5.2 portfolio 不遵守 `--time-limit`

2026-10-22 在 Linux 主機實測（rIC3 1.5.2，crates.io 當時最新版，SHA-256 `f57d2501…182c`）：`rIC3 --engine portfolio --time-limit 3600 model.btor2` 在 PicoRV32 riscv-formal ADD 模型上跑了 69 分鐘仍未結束；`--time-limit 5` 同樣被忽略。portfolio 會啟動十多個 worker process，只殺父行程不會停掉 worker。

1.5.2 吃 BTOR2 時本身也缺 bit-level kind，常導致不收斂，見 [portfolio 組態](portfolio-config-by-version.md)。時限要由外部對整個 process group 執行，grace 用 60 秒可行。

其他觀察：portfolio 中的 `bmc --bmc-kissat` worker 常在 PicoRV32 上 `kissat: fatal error: out-of-memory reallocating from 4294967296 to 8589934592 bytes`；其他引擎照常繼續，不影響 verdict 判讀。退出碼 UNSAT 20、SAT 10、UNKNOWN 30，需與印出的 verdict 一起檢查。

## `--cex` 到達上限時 panic

- 症狀：rIC3 加 `--cex`，跑到上限時在 `lib.rs:147` panic。
- 這是工具失敗，不是 SAT／UNSAT 的結果，要和 timeout 分開記錄。
- 比較各版結果前，另檢查轉檔時的 `-formal` 是否帶入額外 assert／restrict、有沒有 `-zinit`，以及 bad 集合是否相同。
