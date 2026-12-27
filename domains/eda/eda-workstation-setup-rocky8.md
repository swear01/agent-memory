---
title: "Rocky 8 上的 EDA 工作站：Verisium 沒有波形、缺系統套件、授權伺服器拒絕與相容性"
scope: domains/eda
status: active
updated: 2026-12-28
tags: [eda, innovus, xcelium, verisium, rocky8, libcrypto.so.10]
---

# Rocky 8 上的 EDA 工作站：Verisium 波形、系統套件與相容性

## Verisium 沒有波形

只有 `-debug_opts verisium_pp` 不會產生 waveform DB。

1. `xrun -debug_opts verisium_pp -access +r ... -input probe.tcl -run -exit`
2. `probe.tcl` 設 `ida_probe -log -wave -wave_probe_args="tb -all -depth all"`。
3. `verisium_debug -lwd xcelium.d -db ida.db`

## 第二台工作站

- Rocky 8 要先啟用 powertools。補 Development Tools、ksh、tcsh、redhat-lsb-core、libpng12、libXp、motif、Xvfb、X11 字型、ncurses-compat-libs。
- 新機連授權伺服器得到 `ICMP admin prohibited`，是伺服器端拒絕（例如新 IP 還沒登記生效），不是本機防火牆。
- 受限的工具或 PDK 樹以群組權限控管時，用非 root 帳號跑 smoke test，不要沿用舊的成員清單。

## 系統相容性

- IC 6.1.8 在 Rocky 8 缺 `libcrypto.so.10` 時，先核對支援矩陣。IC/DDI 25.10 自帶的 support list 含 Rocky 8/9，6.1.8 只列 RHEL 6/7；裝相容函式庫不等於廠商支援。
- `mcelog.service` 在 AMD Threadripper 上會報 unsupported CPU，可停用。

相關：[cadence innovus stylus vs legacy flow](cadence-innovus-stylus-vs-legacy-flow.md)、[innovus physical check points](innovus-physical-check-points.md)、[nic tx offload silent corruption](../../tools/network/nic-tx-offload-silent-corruption.md)。

私人細節：用 qmd.sh --private 搜尋「EDA 工作站環境」
