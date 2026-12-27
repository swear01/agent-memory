---
title: 舊版 DC、Innovus 與 PrimeTime 在 Ubuntu 26.04 的相容入口（libpcre2、libsasl2、__pthread_unwind）
scope: domains/eda
status: active
updated: 2026-12-28
tags: [cadence, innovus, synopsys, design-compiler, primetime, libsasl, glibc, bubblewrap]
---

原則：相容環境只給該工具的子程序，不要污染使用者的 shell。

## Innovus 25.10：用 wrapper 補環境

wrapper 只在執行 `innovus` 時設定：

- 補上 `libXp.so.6` 和 ncurses5 的 library 目錄。
- 使用安裝目錄裡 `tools.lnx86/lib/64bit/RHEL/RHEL9` 的 library。
- `CDS_SKIP_OS_CHECK_ON_STARTUP=1`。
- 用 `LD_PRELOAD` 載入系統的 `libstdc++.so.6`。

單獨對 Cadence 的檔案跑 `ldd`，會看到 `libcdsQt5*`、`liboa*`、`libtorch*` 找不到。它們在安裝樹裡，launcher 執行時才補路徑，不是真的缺。只有樹裡也找不到的才要補。

共用安裝只在某些主機報缺 `libpcre2-16.so.0`：那些主機沒裝 16 位元版，每台裝 `libpcre2-16-0`。

## DC 2022.12：glibc 內部符號不相容

**症狀：** 在 glibc 2.43 上缺 `__pthread_unwind@GLIBC_PRIVATE`。

補 csh 或 libpng12 沒有用，因為缺的是 glibc 的私有符號。要換整個使用者空間：用 `bwrap` 加 Rocky 的 rootfs 執行，並保留呼叫者的工作目錄、HOME、UID/GID 和連授權伺服器的網路。這樣使用者不需要 sudo 或 Docker。

- 用一個環境變數標記已進入沙箱，避免 wrapper 遞迴呼叫自己。
- 帶進去的 passwd、group 要遮掉密碼欄位。

# PrimeTime 2026.03

## 缺 `libsasl2.so.3`

- 在 launcher 的實際環境裡對 `pt_shell_exec` 查依賴。工具自帶 `shlib2` 和 Qt5，直接 `ldd` 列出的缺件不一定真的缺。Ubuntu 26.04（glibc 2.43）上真正缺的是 `libsasl2.so.3`。
- 從 Rocky Linux 8 官方的 `cyrus-sasl-lib-2.1.27-6.el8_5.x86_64.rpm`（先核對 SHA）抽出 library、SONAME symlink 和 COPYING，放進獨立的 compat 目錄。只在 PrimeTime 2026.03 的環境腳本把它加進 library path。
- 不要把 RPM 裝進系統、改原廠 binary，或用 `.so.2` 冒充 `.so.3`。
- 不想補 library 時，用 Rocky 8 容器。

Tcl 出錯時 PT 仍可能 exit 0，要看完成標記再掃 Error。

用 FSDB 算功耗見 [primetime power blackbox submodules](primetime-power-blackbox-submodules.md)。

私人細節：用 `qmd.sh --private` 搜尋「old eda binaries on new glibc」。
