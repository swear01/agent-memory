---
title: 在 Docker 隔離環境跑 Synopsys 工具（SpyGlass 啟動即崩潰）
scope: domains/eda
status: active
updated: 2026-12-24
tags: [docker, spyglass, vcs, libudev, flexlm, sandbox]
---

# 症狀

容器內 `sg_shell -tcl` 還沒讀設計就停：`realloc(): invalid pointer` 或 `mremap_chunk(): invalid pointer`、`SpyGlass Terminator Signal: 6 [SIGABRT]`、exit 3。只有 `exit -force` 的 Tcl 也會。`sg_shell -help`、VCS、DC 都正常，所以很容易漏測。同一台主機直接執行也正常。已在 X-2025.06、Ubuntu 26.04 重現。

原因：bridge network 的容器只有虛擬網卡，授權程式找不到實體網卡，就改用 `libudev` 掃 `/sys/bus` 和 `/sys/class`，在掃描時崩潰。log 裡 gdb 缺 `libncursesw.so.5` 只是後續訊息，不是原因。

# 做法

- 把一個空目錄唯讀掛到容器的 `/sys/bus` **和** `/sys/class`，只掛一個不夠。授權照常向伺服器取用。
- 掛 `/run/udev` 或 `LD_PRELOAD` libudev 都無效。不需要改用 `--network host`。

# 檢查

開跑前，在容器裡用真實 RTL 把流程會用到的**每個**工具都跑過一次，包括 lint，不能只看 `which` 或 `-help`。SpyGlass 要看到 `Goal Violation Summary` 和 0 Fatals；`STX_VE_485` 是 include 檔找不到，不是環境壞掉。

SpyGlass 在主機上直接執行也崩潰時，看 [Linux 7、NSS 與 snpsmem 相容性](../../machines/hapi-fleet/synopsys-spyglass-linux7-compatibility.md)。
