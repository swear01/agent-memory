---
title: GUPS workstation EDA environment (Innovus/Genus/Xcelium/Calibre)
scope: machines/gups
machine: gups
status: active
updated: 2026-12-22
---

# GUPS 工作站 EDA 環境

- GUPS 是 Rocky 8.10，CIC 腳本寫 `/usr/cad`，這台由 symlink 指到 `/cad`，與 DVLab fleet 的 NFS `/apps` 入口不同。Cadence/Siemens 依 TSRI `lshc` 授權，各工具須實際 checkout。Questa feature 存在不能推論軟體已裝。
- 新 Bash 終端要明確 `source /cad/cadence/CIC/innovus.sh` 才會用 DDI 25.10 的 Genus/Innovus，或 `source /cad/cadence/CIC/xcelium.sh` 用 Xcelium 25.03.005 與 Verisium 25.03.001。子腳本設定的 PATH 無法留在父 shell，所以跑完模擬後若 GUI 命令不存在，先查目前 shell 是否已 source。
- Innovus/Verisium/Calibre GUI 走 X11。查 `X11Forwarding`、`xauth` 與 `xdpyinfo`；不要假設已安裝 xclock，或有 Qt Wayland 外掛。
- Verisium 除錯：用 `xrun -debug_opts verisium_pp -access +r ... -input probe.tcl -run -exit`，probe.tcl 須設定 `ida_probe -log -wave -wave_probe_args="tb -all -depth all"`，再 `verisium_debug -lwd xcelium.d -db ida.db`。只有 `-debug_opts verisium_pp` 不會產生 waveform DB。這門課用 Verisium，舊 SimVision 不列進教材。
- 受限 EDA/PDK 樹用 `root:PDK_approved` 及 mode 750。核對實際群組資格，用非 root 帳號跑 smoke test，不要繼承上課世代的成員快照。
- `/cad/tutorial/innovus_u18_tutorial/` 與 tarball 為學生內容，答案留在本機。
- 舊 teacher instructions、`DONT_USE=` 和 `FIX_HOLD=1` 環境變數已退役，不要再用。
- U18 教材的 PDK 與 Innovus 流程注意事項見 [[u18-tutorial-pitfalls]]。

## ieda2（GUPS2）獨立副本

- 使用者決定 ieda1 與 ieda2 各自獨立安裝，不用 NFS 共用 `/cad`。複製方式：從 ieda1 以 `rsync -aHAX --numeric-ids` 經內網複製整個 `/cad`（約 258GB），建 `/usr/cad -> /cad`，`/etc/hosts` 加 lshc/lstn/lstc。
- ieda1 之後裝新工具，要自己同步到 ieda2。可先 dry-run `rsync -an --itemize-changes` 檢查差異。
- ieda2 另補 EDA 相依（啟用 powertools）：Development Tools、ksh、tcsh、redhat-lsb-core、libpng12、libXp、motif、Xvfb、X11 字型、ncurses-compat-libs 等。ieda1 的 Xfce/xrdp/VNC 桌面沒有裝到 ieda2。
- TSRI 授權對 140.112.186.23 在 2026-12-01 中午前後生效。生效前 lshc 回 `ICMP admin prohibited`，這是 TSRI 端拒絕，不是本機防火牆。
- 從 ieda1 大量傳資料前先看 [[nic-pcie-tx-corruption]]。

## 系統相容性

- `IC/cur` 是 IC 25.10。IC 6.1.8 在 Rocky 8 缺 `libcrypto.so.10` 時，先核對支援矩陣和真實使用需求。IC/DDI 25.10 自帶的 support list 含 Rocky 8/9；6.1.8 自帶的只列 RHEL 6/7，不能把相容函式庫說成廠商支援。
- 升系統前先確認 kernel 對應的 NVIDIA 模組。維護期間避免先升 userspace，否則會造成 driver/library mismatch。重開後分開驗 SSH、xrdp、GPU 和 GUI。
- AMD Threadripper 的 `mcelog.service` 曾報 unsupported CPU，服務已停用。
- OpenSSH 8.0p1 的 curve25519 KEX 可讓 10.1 以上 client 發 post-quantum 警告，應與連線失敗分開看。

相關：[[cadence-innovus-stylus-vs-legacy-flow]]、[[innovus-physical-check-points]]。
