---
title: SpyGlass 啟動或 lint 時崩潰：Docker 內 realloc()、snpsmem 與 NSS、Unknown platform
scope: domains/eda
status: active
updated: 2026-12-28
tags: [synopsys, spyglass, docker, libudev, flexlm, ubuntu, glibc, nss, snpsmem]
---

# SpyGlass 崩潰

## 2026.03：網路帳號 SIGSEGV 或 exit 255，本機帳號正常

**堆疊：** `check.Linux4` 停在 `sml_get_user_name → __getpwuid_r → _nss_systemd_getpwuid_r → malloc_usable_size`。已在 Ubuntu 26.04、glibc 2.43 重現。

**原因：** `snpsmem` 的 `libreplacemalloc.so` 換掉了 malloc 和 free，卻沒有提供相符的 `malloc_usable_size`。查帳號走到 NSS 的 systemd 模組時，兩套 allocator 混用而崩潰。本機帳號在 `files` 就查到，所以不會觸發。

**做法：**

- `nsswitch.conf` 的 passwd、group 把 `nis` 或 `sss` 放在 `systemd` 前面。實際順序還要顧到密碼登入和目錄服務失聯時的延遲，見 [NIS 與 SSSD 登入失敗](../../tools/ssh/nis-sssd-login-failures.md)。
- 改之前保留另一條管理連線並備份原檔。不能改主機設定時，用 Rocky 8 容器。
- 這只是避開觸發點，其他走到 systemd 模組的查詢仍可能崩潰。用網路帳號開新的 SSH，實際跑 `compile_design` 和 `lint/lint_rtl` 確認。
- 開新 shell、設 `SYSTEMD_NSS_DYNAMIC_BYPASS` 或 `SYSTEMD_BYPASS_USERDB` 都沒有用。

## X-2025.06：`Unknown platform: Linux-7...`

平台判斷腳本和內附的 Perl 只認得 Linux 2 到 6。要修 platform selector 和相關 Perl 檔，改前備份原檔。

同版 `sg_shell` 報 `Bad substitution`，是用 dash 執行了只有 Bash 才有的 `PIPESTATUS`。

這些修補不要套到 2026.03。

## 只在 Docker 容器內崩潰，主機上正常

容器內 `sg_shell -tcl` 還沒讀設計就停：`realloc(): invalid pointer` 或 `mremap_chunk(): invalid pointer`、`SpyGlass Terminator Signal: 6 [SIGABRT]`、exit 3。只有 `exit -force` 的 Tcl 也會。`sg_shell -help`、VCS、DC 都正常，所以很容易漏測。同一台主機直接執行也正常。已在 X-2025.06、Ubuntu 26.04 重現。

原因：bridge network 的容器只有虛擬網卡，授權程式找不到實體網卡，就改用 `libudev` 掃 `/sys/bus` 和 `/sys/class`，在掃描時崩潰。log 裡 gdb 缺 `libncursesw.so.5` 只是後續訊息，不是原因。

**做法：**

- 把一個空目錄唯讀掛到容器的 `/sys/bus` **和** `/sys/class`，只掛一個不夠。授權照常向伺服器取用。
- 掛 `/run/udev` 或 `LD_PRELOAD` libudev 都無效。不需要改用 `--network host`。

**檢查：** 要看到 `Goal Violation Summary` 和 0 Fatals；`STX_VE_485` 是 include 檔找不到，不是環境壞掉。

私人細節：用 `qmd.sh --private` 搜尋「spyglass linux7 nss snpsmem」。
