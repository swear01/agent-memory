---
title: Closing the last few ps of post-route setup in Innovus — curated ecoChangeCell beats broad upsizing or repeated optDesign
scope: domains/eda
tool: innovus
status: active
updated: 2026-12-21
---

# Innovus post-route 收最後幾十 ps setup

CVSD 2026 期末 SCE（tsmc13，28 顆 SRAM macro，1.80 ns，margin-0 floorplan，密度約 91%）實測：

- **同一個 DB 反覆 `optDesign -postRoute` 會越跑越差**：從 −0.022 ns 的 DB 再跑，結果是 −0.05、−0.17、−0.36、−1.83，甚至 −9.7。高密度下 optDesign 的 upsize/buffer 會擠壞 placement 與繞線。
- **大範圍 upsizing ECO 會發散**：把整批違規 path 上的 cell 一起放大，setup 從約 −0.1 惡化到 −0.30／−0.67。原因是輸入電容變大，把上游的弱 driver 拖慢。
- **有效的作法是只換關鍵的 launch flop**：只把關鍵 path 起點的 DFFQ 換成 DFFH 類（clk→Q 較快），setup 收到 −0.022，hold、DRC、connectivity、antenna 與 post-sim 都乾淨。
- **剩下的幾十 ps 用手挑的 ECO 清單**：從 timing report 挑出單級特別慢的 XL gate 與 clk→Q 慢的 flop，逐顆執行 `ecoChangeCell -inst I -cell C`，接著 `refinePlace -eco true` 與 `ecoRoute`，再跑 `ecoRoute -fix_drc`、addFiller、檢查與輸出。每顆都 `catch` 並印出 rc，cell 名稱打錯才看得到。
- **換 netlist 要重跑 APR**：在同一個 floorplan 上換成另一版綜合的 netlist，結果是 −0.24 setup，post-sim 有上千個 timing violation。
- **Innovus 的 setup 與 post-sim 可以不一致**：setup −0.022 的 run，post-sim（native SDF）仍是 0 violation。但交付規則若要求 setup ≥ 0，post-sim 乾淨不能代替 setup。

相關：[[innovus-physical-check-points]]

## Restored DB: do not re-load or re-propagate constraints (verified 2026-11-24, Innovus 25.x, CVSD final SCE)
- On a `restoreDesign` of a post-route DB, both `update_constraint_mode -sdc_files ...` and a bare `set_propagated_clock [all_clocks]` wipe the I/O latency CCOpt set at CTS. Every in2reg/reg2out path then reads about -0.5 ns setup and hold (the `default` path group), while reg2reg stays correct.
- To retime under a changed uncertainty, change only that value: `set_interactive_constraint_modes [all_constraint_modes -active]; set_clock_uncertainty -hold 0.1 [get_clocks clk]; set_interactive_constraint_modes {}`.
- Curated single-path setup ECO (ecoChangeCell + refinePlace -eco + ecoRoute): upsizing a failing output flop to an HQ flop can move the miss to its D pin (larger setup). A same-family drive-up (DFFQX2 -> DFFQX4) plus upsizing the D-side high-fanout driver closed a -0.006 miss to 0.000.

## Route-DRC loop and run-to-run spread (verified 2026-11-25, Innovus 25.x, CVSD final SCE at 1.791 ns)
- A timing-gated DRC repair loop (`ecoRoute -fix_drc` + postRoute opt, up to 8 rounds) does not converge monotonically: later loops often trade DRC for -0.2 to -0.4 ns. Save a checkpoint (`saveDesign DBS/pr_best`) on every improvement, stop after 3 stalled loops, and restore the best before signoff. Rank loops as closed first, then hold ≥ 0, then WNS minus 5 ps per DRC marker; ranking "DRC 0 first" picked a -0.295 loop over a -0.071 / 2-DRC one.
- At a marginal period the same flow swings 0.1-0.3 ns run to run. A single good run (-0.004) did not reproduce on rerun (-0.06 to -0.30). Judge a lever by several runs, not one.
- Local M2/M3 short hotspots move with any placement perturbation. Shifting the M6 stripe start offset by 30 µm took one run from 114 to 10 DRC markers, but combining that with `place_global_cong_effort high` gave 45. Treat stripe offset, congestion effort and partial blockages as seed-like perturbations, not additive fixes.
- Single-cell upsizing ECOs next to SRAM macros fail `refinePlace -eco` legalization (IMPSP-2021), and deleting plus ECO-rerouting marker nets clears the DRC but costs about 60 ps. Leave whitespace near macros if post-route ECOs are planned.
- `reset_path_exception` on a restored DB needs interactive constraint mode, or it fails with TCLCMD-1048: `set_interactive_constraint_modes [all_constraint_modes -active]; reset_path_exception; set_interactive_constraint_modes {}`.


## Selected-net routing after manual SRAM stitches

Innovus 25.10-p002_1 的 SCE-61 在已有手工跨層接點的 routed DB 上，指定 5 條 nets，使用 `setNanoRouteMode -route_selected_net_only true` 及 `ecoRoute -target -modifyOnlyLayers 1:4`。Router 日誌實為 13 條 selected。Fresh GDS 確認 3 條窗外 SRAM 網的 M2/M4 landing stubs 消失，7 個 layer-specific 端點脫離原根。DEF 邏輯負載、top comparator、antenna 和正式 DRC 都未報異常。

需保護既有手工修線時，將 router scope 輸出視為診斷。驗收 fresh-restore 的全網 DEF ROUTED delta、路窗外 GDS XOR 和原名 ICV 的全 raw endpoint partitions，包含同一 macro pin 的分層接點。用離線 pin-access 證明時，須把鄰近 via instance 內的 metal 和 cut 一起展開。 [SCE-61 實測](https://github.com/swear01/cvsd-final-sce/blob/d5755adc98b60a6f05628100f552a8111ff6604a/exp/area/safe-fp/sce61-cone-fold.md)

## 區域時鐘的低脈寬與資料 setup

在同一 fresh DEF/GDS 與保存的 RCDB 上，先用 `set_global report_timing_format {instance arc cell net slew load delay arrival required}` 取低脈寬的 early rise／late fall，以及資料 setup 的 late rise。用原生每級 slew、load 與延遲校準 Liberty 的變更量。SCE 的實例中，單純加速分支源級雖修正低脈寬，卻把最緊 SRAM 輸入 setup 的估算壓到零附近；同時加可受控的獨立主幹負載，實測讓脈寬與 Q setup 一起轉正。幾何模型曾把原候選的低脈寬預估為正，原生結果仍約負 20 ps。最後驗收用新抽取、原約束、完整 setup/hold 及雙角 SDF，而非沿用模型數字。

在選 filler 位置時，對新元件全高、完整 M1 的真 GDS 和原 LEF PG pin 都驗間距，包含同邊零面積接觸。SCE-123 的 CLKINVX4 VDD LEF 右邊正好碰原信號 VIA12 M1 左邊。連通與正面積交集檢查都未發現，fresh Innovus 則記為 Metal Short。換位時讓背景窗涵蓋完整 cell 與周邊間距，不可只掃 A/Y 落孔高度。比較 DEF/GDS 的精確差分，需把 top PATH 和 stock via SREF 內的 enclosure 合併，單驗 PATH 會誤報增減。見 SCE 專案帳本 SCE-123／123B。

對 filler ECO 預檢，另外展開新元件原 LEF 各層 OBS 與 signal pin 間距，對照原 DEF 線段與 via enclosure。SCE-124 的兩顆 TIELO 不碰實際 GDS M1，但原 LEF OBS 和既有網的 M1 有正面積重疊，fresh native 仍報 SHORT。搬移前還須辨識從舊網移交的導體是哪一類，勿把已移除 via 的多餘 enclosure 改寫成兩段普通 PATH。它們雖與新主路同根，仍會形成未消費的尾線。用 IMPVFC-94 座標反查實際 PATH 與 cuts，只裁不消費的區段，再逐端點核對原接觸及全片 GDS scope。此例換位與裁尾後 native 回到原 932 筆、conn 0/0。見 SCE 專案帳本 SCE-124。

## CBDK 130 nm 舊 ICECAPS 與 signoff RC

Innovus 25.10-p002_1 對 CBDK 130 nm 套件的 `icecaps_8lm.tch` 實測，IQuantus high 以 `EXTIQUANTUS-291` 指出只有舊 ICECAPS 模型且缺必要 RCgen 模型。Standalone Quantus signoff 在內層以 `EXTGRMP-341` 回報 LEF 到技術層映射缺失，外層卻可能只顯示 `IMPEXT-5016` 和 `No such file or directory`。先讀內層 extractor log 判斷是模型、映射還是執行檔問題。要驗 signoff，先取得對應製程的 RCgen techfile 和 CCL layer map，再從小型 routed DB 實跑 signoff `extractRC`，確認成功抽取後才採計 STA。原 cap-table 的 low-effort 結果適合流程診斷。同一套件在 gups 的舊 routed SCE295 DB 實跑 TQuantus medium，回 `NREX-87`／`NRIF-19`。SCE226 的同檔成功收據是 Native Detailed low。使用 TA 套件做 APR 時，保留 medium 的錯誤碼，改用 native low 繼續產出並標註實際抽取引擎與 effort。見 CVSD SCE295 finish 的 signoff／high 探針。

## 先挑 placement，再做少量 ECO（2026-12-21，CVSD SCE v4，1.600 ns、97 rows 實測）

- 多個 density／seed 的抽樣，先用 CTS 後的 TNS 排序再決定要對誰做 ECO。CTS TNS −9.7 的那一版，繞線後 reg2reg 只剩 −0.006 ns／9 條，幾顆 clock tap 加單點 upsize 就收斂。差距大的版本用 ECO 追不回來。
- 差距還大時，放大失敗 endpoint 上的 cell 比縮小非關鍵 cell 有效。
- Innovus STA 要收到 ≥ 0 才停。−0.001 ns 的版本在 VCS 1 ps 精度的 post-sim 仍有一個真的 −2 ps setup violation。
- 新增的 clock tap 緊貼 flop 時會擋住該 flop 的 D pin，留下修不掉的 M2 spacing DRC。把 tap 移開後 DRC 歸零，反覆 `ecoRoute -fix_drc` 沒有用。
- 輸出 path 差幾 ps 時，先看 output driver 離 pin 多遠，移近或 upsize 比改前級有效。
