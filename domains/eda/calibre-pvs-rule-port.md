---
title: 用 Calibre 跑 PVS 規則檔（PVL 轉 SVRF）與無桌面截圖 RVE
scope: domains/eda
status: active
updated: 2026-12-22
---

# 用 Calibre 跑 PVS 規則檔與截圖 RVE

## 先選對機器

- 開工前先讀 `/apps/eda/README.md`；它寫明哪些工具要進容器。只查 `/cad` 或 `/usr/cad` 會漏掉 `/apps/eda` 的工具，誤判為沒安裝。
- `Invalid operating system environment, VENDOR=unknown OS VERSION=26`：Calibre 不支援該主機的 Ubuntu，不是授權問題。改用 Rocky 8 主機（`. /cad/mentor/CIC/calibre.sh`）或 `/apps/eda/docker-shell`。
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
5. 不要用 `pgrep -f`/`pkill -f` 比對含自己指令字串的樣式，會殺掉自己的 SSH shell。

相關：[[calibre-container-licensing]]、[[eda-environment]]。
