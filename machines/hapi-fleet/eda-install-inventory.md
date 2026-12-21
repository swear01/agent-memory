---
title: DVLab fleet 商業與開放源碼 EDA 安裝盤點
scope: machines/hapi-fleet
project: dvlab-mis
status: active
confidence: high
created: 2026-09-11
updated: 2026-12-22
tags:
  - eda
  - abc
  - synopsys
  - cadence
  - tsri
  - yosys
---

# Fleet EDA 選版、共享 NFS、授權與驗證

- **同一個 Synopsys pointer 回 socket error。** Athena 的 Calibre 隨附 Siemens lmstat 曾失敗，`/apps/eda/cadence/IC/cur/tools.lnx86/bin/lmstat -c "$SNPSLMD_LICENSE_FILE" -f Design-Compiler` 與 `-f DC-Ultra-Opt` 查詢均成功。先換這支 FlexNet lmstat 複查席位，再用實際工具證明 checkout。
- 正式目錄 `/apps/eda/<vendor>/<package>/<full-version>`。乾淨 shell 用 `source /apps/eda/<vendor>/<tool>.sh @ver` 列版，再選 full version；舊 CIC 腳本是固定版。登入只載必要入口或 license pointer。License checkout 要實際跑功能，不能只看 source／lmstat。版本切換避免疊加 PATH、LD_LIBRARY_PATH 與 VCS GCC shim。
- `/apps` 由多台共用 NFS，更新只做一次，逐台以一般帳號和正式路徑驗證。`/etc/environment`、早期 service、非登入 zshenv 不放 NFS PATH。模擬產物、FSDB、simv、csrc 和 Verdi log 用本機 `/tmp` 或 `/var/tmp`；工具 cold start 的小檔延遲不是 simulation 計算本身變慢。不因舊快照批次 remount 或 reboot。
- 登入 `dvlab-env.sh` 會把自己的目錄插在最前，用較晚執行的 `/etc/profile.d/zz-dvlab-apps-path.sh` 提供 `/apps/bin`。`Z20-dvlab-apps.sh` 提供共用登入環境；不可恢復 `/etc/environment` 的 NFS PATH 或從非登入 zshenv 存取 NFS。驗證 login shell 的命令解析及 shared env，功能 smoke 在新 Bash 手動選版。別用 `nobody` 模擬 login（它是 nologin），也別因啟用工具就直接讀出 license／NIS 設定的敏感內容。
- Fleet `/apps` 共用 Gaia `192.168.1.200:/volume1/apps` NFSv4，詳細 ACL 和 automount 驗證見 [Mazu 掛載](../mazu/apps-nfs-mount.md)。首次掛載先以一般帳號查可達與讀取，不批次 chmod。沒有額外複製 EDA 樹，也不重建 `/usr/cad`。
- 選工具版和相容 container 是兩件事。缺 library 先在 launcher 真實環境查依賴，再選相容容器或該版局部 compat lib，避免改系統 SONAME、全域 LD path 或原廠 binary。功能 smoke 通過才發布 `.eda-installed`／`cur`；保留舊版與容器使用的 `/apps/cad`，不可直接改共享 hardlink inode。
- `docker-shell` 用 `--cidfile` 追蹤自建 container、保留 stdin、Bash wait/trap，只清該實例；直接殺 Docker CLI 可能留下服務與 license。ADMS host-network vendor RPC 報 bind error，查短主機名是否走到公網/NAT；已用容器內本機 host mapping 修復。VC Formal 等吃 heredoc stdin 時用 `</dev/null`，否則後續 assertions 可能未執行。Exit 0 需加完成 marker、功能證據與 Error scan。
- vManager 24.03 和 Xcelium 25.03.005 使用本機磁碟專案和 `/apps/eda/cadence/vmanager-session -exec regression.tcl`，state 綁 owner/版本/主機並鎖定，拒絕 symlink/NFS/CIFS。Client profile localhost 不保證 Jetty 無 wildcard listener；走 helper 認證與退出後 stop，驗錯密碼及 ports closed。狀態要自備份，舊 `-local` 已退役。Batch 不等於 GUI 或 coverage merge 通過。
- SAED32 RVT 正式位置 `/apps/cad/cell_library/SAED32_EDK/lib/stdcell_rvt`，不留舊 `SAED_EDK32_28nm` symlink。官方 archives/verification 在新根目錄；minimal synthesis 已驗，P&R/signoff 未驗。使用者不要 SAED 2013 compiler，不再下載／安裝；原 ARM compiler 是另一套。
- ARM compiler 需要 i386 的 `libxt6t64`、`libxtst6`、`libxp6`。Ubuntu 26.04 舊 `libxp6` 依賴過渡 `multiarch-support`，官方 archive 之過渡包不替換 glibc。照原始 pinned 收據核對 SHA，APT simulation 要求不移除／不升級既有套件；實測 bundled JRE 和實際 compiler。PT 的四台 native smoke 範圍與此分開。
- TSRI eTAS 要走 `https://etas.tsri.niar.org.tw/tsrisso` 的完整 callback；單登入舊 portal 後 API 401 不代表沒授權。以當下 allow-download 目錄核對版本／sp，學界 SolvNetPlus 當時無軟體下載權。Windows Tanner/PADS、Assura 新裝及 standalone Questa 明確排除，別重跑舊下載佇列。
- ABC/Yosys 為五台各自 host-local 系統安裝，Yosys 指定 `/usr/local/bin/abc`。查一般帳號解析及 synth/ABC pass；GTKWave 與 OSS CAD Suite 並非共用基線。學生入口、版本與 limits 以 `/apps/eda/README.md` 和實測為準。
- 部分工具的特定版本有公開 source 的 smoke，不能推論全部 GUI/PDK/signoff。如果 IC Workbench 官方範例只能選取、不能編輯，先查 `cell edit_state 1`。VC Formal smoke 要有 proven 且 non_vacuous；IC Validator 至少有正常及刻意違規 GDS 對照。

其他工具的相容性細節：PrimeTime 見 [[primetime-libsasl-compat]]；Innovus 與舊版 DC 見 [[ubuntu-compat-wrappers-innovus-dc]]。
