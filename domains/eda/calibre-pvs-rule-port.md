---
title: Calibre：用 PVS 規則檔（PVL 轉 SVRF）、無桌面截圖 RVE，與容器內 v2lvs exit 134
scope: domains/eda
status: active
updated: 2026-12-28
tags: [calibre, pvs, pvl, svrf, v2lvs, docker, PID 1, license, rve, xvfb]
---

# Calibre v2lvs 在容器裡 exit 134

Calibre 2026.3_27.19、Rocky 8 容器實測。

- **症狀：** `v2lvs` 授權失敗、exit 134，但授權 server 與 vendor daemon 都正常，`calibrelvs` 也能 checkout。
- **原因：** wrapper 內層寫成 `bash -lc 'source ...; exec v2lvs "$@"'`，v2lvs 因此成為容器的 PID 1。
- **修法：** 拿掉內層 `exec`，寫成 `bash -lc 'source ...; v2lvs "$@"'`，讓 shell 當 PID 1。其餘條件（image、主機、UID/GID、network、授權設定、input、mounts）不變時，exit 134 變成 exit 0。外層的 `exec docker run` 可以保留。
- **確認：** 成功的 log 會有 `calibrelvs license acquired.`。沒有名為 `calibre_v2lvs` 的 feature，查不到它不代表缺授權。

無效或無關的方向：

- 補容器使用者資料或改 HOME 沒有用。使用者名稱的警告在修好後仍會出現，不是根因。
- 已有授權設定時，不必另外補 `MGLS_LICENSE_FILE`。

這是此版本與環境的結果，不能推到所有 EDA 工具；更底層的原因沒有定位。

## 先選對機器

- `Invalid operating system environment, VENDOR=unknown OS VERSION=26`：Calibre 不支援該主機的 Ubuntu，不是授權問題。改用 Rocky 8 主機或 Rocky 8 容器。
- 有 `pvs.cshrc`、`pegasus.cshrc` 不代表已安裝；`/usr/sbin/pvs` 是 LVM。授權要用 `lmstat` 查 feature：PVS 是 `Phys_Ver_Sys_*`，Pegasus 是 `Pegasus_*`。

## PVL 轉 SVRF

兩者語法幾乎一對一，可寫轉換器；遇到不認得的敘述要直接報錯。會卡住的地方：

| SVRF 錯誤 | 原因與處理 |
| --- | --- |
| `NUM3` | 門檻為 0（該檢查被停用）。改成空結果，不要換成很小的數字 |
| `KEY4 ... measure all` | `MEASURE ALL` 只能用在兩層檢查；由同一層衍生的兩個 edge layer 也算一層 |
| `KEY10 ... inside also` | 兩個輸入被視為同一層，例如 `NET AREA RATIO` 的輸出和它的輸入。加 `AND (EXTENT)` 讓它獨立 |
| `INP5 identical input layers` | 同一層對自己取 coincident edge，改用 `LENGTH x > 0` |
| `DEV8 ... PLUS` | R/C/D 的 pin 名是 `POS`、`NEG` |

- LVS 只差空的 filler cell 時，加 `LVS SPICE CULL PRIMITIVE SUBCIRCUITS YES`。Verilog 先用 `v2lvs` 轉 SPICE。
- 驗證：違規的規則、數量、座標都要和 PVS 結果相同；再用故意畫錯的 GDS 和改錯一條線的 netlist 確認抓得到。0 違規本身不算證據。沒有 trace property 時，CORRECT 不含 W/L。

## 沒有截圖工具時抓 GUI

1. `Xvfb :N -screen 0 1600x1000x24 -extension Composite -fbdir DIR`，不要開視窗管理員（metacity 會蓋住內容）。
2. `calibredrv -m x.gds -rve drc.db`，或 `calibre -rve svdb TOP`。
3. 複製 `DIR/Xvfb_screen0`，用 `ffmpeg -f image2 -c:v xwd -i s.xwd -vf format=rgb24 out.png`。整片空白通常是 alpha 通道造成，不是程式沒畫。
4. 點擊與移動視窗用 Python `ctypes` 呼叫 `libXtst`、`libX11`。

私人細節：用 `qmd.sh --private` 搜尋「calibre pvs rule port」。
