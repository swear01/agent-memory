---
title: rIC3 portfolio 設定與 CEX panic（NeuroAbs PicoRV32 實驗）
scope: project
project: rtl-relate
status: active
created: 2026-10-22
updated: 2026-12-22
tags: [ric3, btor2, kind, bmc, cex, picorv32]
---

- **rIC3 1.5.2 的 BTOR2 portfolio 缺 bit-level kind，PicoRV32 B0 需要 depth 21。** 復現可用 `-e kind --step 1`。正式比較使用同一 master、預設 `bl_default` 及相同綁核。
- **HWMCC'24 版只看 bad[0]。** 比較時要檢查 `-formal` 是否帶額外的 assert/restrict、`-zinit` 和 bad 集合。
- **rIC3 `--cex` 到限會在 lib.rs:147 panic。** 另有 timeout 的紀錄。
- 版本設定見 [[tools/ric3/portfolio-config-by-version]]。
