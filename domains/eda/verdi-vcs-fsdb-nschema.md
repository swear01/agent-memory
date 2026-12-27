---
title: Verdi X-2025.06：VCS 產生 FSDB、nSchema 截圖與無螢幕執行
scope: domains/eda
status: active
updated: 2026-12-28
tags: [synopsys, verdi, vcs, fsdb, nschema, xvfb]
---

# Verdi X-2025.06 與 VCS

## `Undefined System Task call to '$fsdbDumpfile'`

VCS 沒有連到 Verdi 的 PLI，exit 255。在同一個 shell 先載入 VCS，再載入 Verdi 的環境，編譯加 `-debug_access+all -kdb`。2026.03 的 PLI 行為不同，見 [PrimeTime 功耗與 FSDB](primetime-power-blackbox-submodules.md)。

用 `-ucli -do <file>.tcl` 執行時，同一個原因的症狀可能是停在 Tcl 的 `fsdbDumpfile` 那行並印 `/bin/sh: 0: Illegal option -h`。不用改 Tcl。查 `echo $VERDI_HOME` 與 `command -v verdi`：只載入 VCS 時兩者可能都是空的，VCS 環境腳本裡的 PLI 路徑也可能指到不存在的目錄。

在 `set -euo pipefail` 的腳本裡，載入廠商環境前先 `set +e +u`，載入後恢復，並自行檢查 `VCS_HOME`、`VERDI_HOME` 有值。

不開 GUI 查訊號：

```bash
fsdbreport dump.fsdb -s "/tb/dut/q" -bt 0 -et 220 -o q.txt
```

## 畫電路圖

nSchema 只載 FSDB 不夠：編譯時加 `-kdb`，開啟時用 `-dbdir simv.daidir` 或 `-f filelist.f`。

存成 PNG，用 `verdi -play <file>.cmd`：

```tcl
set s [schCreateWindow -delim . -scope tb.dut]
schFit -win $s
schCapture -win $s -file out.png -region 0 0 5000 5000
```

## 沒有螢幕

- `verdi -batch` 仍可能報 `Failed to create DISPLAY`。用 `xdpyinfo` 測 display，`/tmp/.X11-unix` 裡的 socket 可能是死的。
- 可用 Verdi 安裝目錄內附的 `bin/Xvfb`：`Xvfb :99 -screen 0 1920x1080x24 -nolisten tcp -fp /usr/share/fonts/X11/misc`，再設 `DISPLAY=:99`。它的預設字型路徑不存在時會報找不到 `fixed`；`-fp` 只給一個存在的目錄。
- 清理時用 PID。GUI 的程序名通常是 `Novas`，而 `pkill -f verdi` 會連路徑含 verdi 的 Xvfb 一起殺掉。

私人細節：用 `qmd.sh --private` 搜尋「verdi vcs fsdb nschema」。
