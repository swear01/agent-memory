---
title: SCE 的 CCOpt skew-group 要從繞線後的 clock sink 驗證
scope: projects/cvsd-final-sce
status: active
updated: 2026-12-05
---

SCE 用 CCOpt 指定群組 insertion delay 時，先確認成員與設定值，再從完成繞線與 trim 的同一份 DB 量實際到達時間。SCE383 draw d 在 CTS 的 `setup.late` 對 SRAM 和 launch hubs 分別報 1.077、1.159 ns，繞線後 G2 慢角的群組均值卻是 1.2469、1.2032 ns。這足以改變是否繼續評分的決定。

在 G2 的 propagated clock、SI off、零 uncertainty 與 source latency、`av_max` 狀態下，逐一讀實體 CK／CLK pin 的 `arrival_max_rise`。以每個 sink 等權計算均值，列出成員數，並用 `all_registers -edge_triggered` 對帳 FF 和 SRAM；ICG 另列。同步比較其餘 FF 及 OUTINS 的平均位移，寫明 FF 母體是否包含 OUTINS。SCE383 第二輪規定 SRAM 和 hubs 兩個繞線後均值都在各自絕對 target 的 ±15 ps 內，才進 G2 評分。

有 slack 上限的 setup pair dump 只適合交叉核對出現的 launch pin。SCE383 採 0.25 ns 視窗時，兩個 draw 各只含 20/28、24/28 個 SRAM launch pins。逐 pin 比對五份 DB，兩種讀法的 SRAM 與 hub 在相同成員上的差距均不超過 0.5 ps。應核對 coverage，再判斷群組是否達標。[SCE383 round 1 證據與 round 2 判準](https://github.com/swear01/cvsd-final-sce/blob/3c87df2cfc9b1e9f23338e976ad8208b6b6b72b9/exp/goal/LEDGER.md#1205-0309-sce383-round-1-results-and-round-2-launch)

Innovus 25.10 讀入 SCE 的 PODv2 placement 後，若 `ccopt_design` 在建樹前報 `IMPCCOPT-2440`，改用 `clock_opt_design`。測首次建樹的 useful skew 時保留完整命令。加上 `-cts` 會關閉該步的 datapath optimization 與 useful skew。如 SCE387 A2，只測首次建樹的 extreme effort 時，呼叫前用 `getOptMode -usefulSkewCCOpt` 讀回原值 `standard`，設定並確認 `extreme`。命令返回後還原原值。若要比較首次建樹的效果，兩組都應明設並讀回相同的 `-usefulSkewPostRoute`。[SCE387 配方與 PODv2 重啟紀錄](https://github.com/swear01/cvsd-final-sce/commit/27c5be8d6e4dff7fd04ad7859771618487b0e182)
