---
title: VCS 在 Ubuntu 上的問題：GCC 15 編譯失敗、dash 語法錯誤、Bubblewrap 內的連結錯誤
scope: domains/eda
status: active
updated: 2026-12-28
tags: [synopsys, vcs, gcc, ubuntu, bubblewrap, dash]
---

# VCS 的編譯器相容性

## `implicit declaration of function 'vcs_simpSetEBlkEvtID'`

**原因：** VCS X-2025.06 產生的 C 程式有未宣告的函式，GCC 14 起把它當成錯誤。與 Verilog 無關。Ubuntu 26.04 預設是 GCC 15。

**做法：** 只替 VCS 換編譯器。建一個目錄，裡面的 `gcc`、`g++` 分別指向 `/usr/bin/gcc-12`、`/usr/bin/g++-12`，在 VCS 的環境腳本把它放到 PATH 最前面，`VCS_CC` 也指向它。GCC 12.5 已通過編譯加模擬的小測試。

**這些不行：**

- 只設 `VCS_CC` 或只傳 `-cc`：產生的 Makefile 仍用 `CC_CG=gcc`，又抓回 GCC 15。
- 載入 VCS 內附的完整 GCC 12.3 環境：它的 binutils 2.33.1 不認得 `.relr.dyn`，會在連結 `libm`、`libmvec` 時失敗。
- `-Wno-error=implicit-function-declaration`：能過，但只是把警告壓掉。
- 用 `update-alternatives` 改全系統的 GCC：會影響其他專案。

## Bubblewrap 內連結 simv 失敗

**症狀：** VCS 2026.03 在主機上正常，沙箱內報 `libvcsnew.so: undefined reference`（例如 `snpsGroupGetActive`、`vfs_timestamp`）。

**原因：** VCS 辨識不出 Ubuntu，連結時少了 `-Wl,--no-as-needed`。先比較兩邊的 g++ 連結命令確認。

**做法：** 只掛 `/etc/os-release` 不夠，還要唯讀掛入主機的 `/etc/lsb-release`。另確認 `awk` 經 alternatives 指到的檔案在沙箱內存在。

## Ubuntu 上 VCS 2026.03 啟動或編譯時報 shell 語法錯誤

**原因：** Ubuntu 的 `/bin/sh` 是 dash，而 VCS 的入口、子腳本和內部寫死的 `/bin/sh` 命令用了 Bash 語法。只改 `vcs` 第一行的 shebang 不夠。

**做法：** 讓該主機的 `/bin/sh` 指向 Bash，用 `dpkg-divert` 保留套件原本的連結（連同 `sh` 的 man page），套件更新才不會蓋回去，並留一份回復腳本。這會影響全機所有用 `/bin/sh` 的程式：先在隔離環境驗證再逐台套用，前後比對 `systemctl --failed`，並查 SSH、排程、容器和登入服務。`vcs` 直接編譯與 `vlogan` → `vcs` 兩條流程都要測。

五台 Ubuntu 26.04 主機照此通過。Calibre 的 shell 錯誤也會消失，但接著被它自己的作業系統檢查擋下（`VENDOR=unknown OS VERSION=26`），仍要用相容環境。

私人細節：用 `qmd.sh --private` 搜尋「vcs gcc15 and bubblewrap link」。
