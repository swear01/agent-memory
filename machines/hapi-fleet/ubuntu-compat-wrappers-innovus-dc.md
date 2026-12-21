---
title: Ubuntu 26.04 上 Innovus 25.10 wrapper 與舊版 DC 2022.12-sp6 的 glibc 相容入口
scope: machines/hapi-fleet
project: dvlab-mis
status: active
confidence: high
created: 2026-09-11
updated: 2026-12-22
tags:
  - eda
  - cadence
  - innovus
  - synopsys
  - dc
  - glibc
  - ubuntu
---

# Innovus 25.10.000：Ubuntu 26.04 原生相容 wrapper

- `/apps/eda/env.sh` 的 `cadence/innovus` 在 Ubuntu 上把 `/apps/eda/.compat/innovus/bin`（symlink 至 `/apps/bin/innovus`）插到 `PATH` 最前。
- `/apps/bin/innovus` 只在執行 `innovus` 時於子行程掛入 `virtuoso-native`（`libXp.so.6`）、`ncurses5`、`ubuntu`、`INNOVUS*/tools.lnx86/lib/64bit/RHEL/RHEL9`、`CDS_SKIP_OS_CHECK_ON_STARTUP=1` 與系統 `libstdc++.so.6` `LD_PRELOAD`，不汙染父 shell。

# 舊版 DC：glibc 不相容與正式入口

- 新 Bash `source /apps/eda/synopsys/synthesis.sh 2022.12-sp6` 後執行 `dc_shell -f synth.tcl`。
- 舊 binary 在 Ubuntu 26.04／glibc 2.43 的 `__pthread_unwind@GLIBC_PRIVATE` 缺件無法靠補 csh/libpng12 修。
- 正式入口只在該版用 `/apps/eda/.compat/dc-2022/run`；既有 `bwrap` 與 Rocky r7 rootfs 保留 caller cwd/HOME/UID/GID 和網路授權。學生不需要 sudo、Docker 或自行開容器，這是相容環境而非安全隔離。
- `EDA_DC_RUNTIME=1` 只在子程序防遞迴；passwd/group 遮蔽認證欄位。
- 用 `/apps/eda/.compat/dc-2022/check.sh` 驗空格路徑、重複 source、無效版和同 shell 換版被拒，確認 mapped Verilog 由 caller 擁有。
- Tcl `analyze` 對空格檔名用 `[list $env(EDA_CHECK_RTL)]`。
- 一般帳號還需實際編譯和模擬，不能以 command resolution 代替。
- 原始改動備份查 `/apps/eda/.admin/dc-entry-20260928/`；Design Vision GUI 和其他版本需各驗。

相關：[[eda-install-inventory]]
