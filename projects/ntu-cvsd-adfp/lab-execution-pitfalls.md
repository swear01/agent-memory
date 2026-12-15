---
title: CVSD Lab 的 SDF、PrimeTime、Innovus 與共用 ADFP 陷阱
scope: projects/ntu-cvsd-adfp
status: verified
updated: 2026-12-16
---

- **找不到獨立的 ADFP Lab，或擔心用了錯的 VM。** 先查 COOL 作業列表與[本次公告](https://cool.ntu.edu.tw/courses/62338/discussion_topics/556675)，只看編號 Lab 或教材會漏掉。115-1 全班須在 ADFP workstation 使用指定製程合成，交面積、時序和閘級模擬截圖。先按[帳號公告](https://cool.ntu.edu.tw/courses/62338/discussion_topics/528541)核對校信配發的個人帳號、課程入口、遠端提示字元與 home，再核對實際載入的合成庫和模擬庫。
- **115-1 CVSD 固定 VM（2026-12-11 起）。** 依 [NTU ADFP Discord → bug-or-question → 登入異常，助教原文](https://discord.com/channels/1479435744844976230/1578031408557850664/1580971438196654170)，Guacamole 展開課程群組，依 cvsd-NNN 帳號尾數 1–9 選同號 cvsd-VM，0 選 VM-10。本使用者選 cvsd-VM-2，先核對 hostname 再開工。舊 115-1-cvsd 入口僅過渡保留，勿從最近使用的共用入口進去。/share1 共用，檔案可見不能判斷 VM。每人 24 GB、16 核，Innovus 設 setMultiCpuUsage -localCpu 16 以內，不並跑多個 APR。背景程序留在原 VM，登出後仍計入限額。遵守課程與平台資料限制，不把帳密、製程檔或工作站畫面存入共享記憶。
- **Guacamole 顯示等待或選檔後找不到輸入。** VPN up 和入口可開只證明入口可達。專用 Chromium 的畫面與視窗文字不同步時，重開該入口並確認 XFCE 和終端實際回應。先從側欄開啟個人 home 裝置、確認當前目錄再上傳，核對遠端清單或終端。若輸入法攔截或快捷鍵打成字母，先確認英文輸入和前景，改傳短檔名腳本，在 cb 環境用短指令執行。
- **VCS 功能通過仍有 SDFCOM_NL。** 115-1 Lab 3 ALU 換 N16 後，SDF 2.1 與 3.0 都觀察到負 recovery 限制警告。用 `+sdfverbose` 核對警告類別與總數、SDF TIMINGCHECK 和模型對應檢查。分開報功能、setup slack、標註錯誤與警告。不可把正 slack 當 reset 檢查通過，也不要把自訂零警告檢查當成助教要求。不得以屏蔽警告、改製程庫或改掉負值宣稱已解決。

- **忽略規則刪到 Lab1／Lab2 的必要輸入，或歸檔時覆蓋已交 PDF。** Git 留英文頂層 Lab 目錄和重跑必需的 source、bench、filelist、reference；老師提供的 `Lab2_alu_s.v`／`Lab2_alu_s.sdf` 與 Lab1 標準答案 `program_out.txt` 要保留，製程 library 只保留引用，不存大 FSDB/VCD、工具 binary 或 cache。Drive 各 Lab 分 `materials/`、`submission/`、`evidence/` 並用 SHA256SUMS 核原始 PDF、回條與必要證據。舊 `verify_adfp.sh` 依賴指定 home 輸入與固定日期目錄，先讀 README；歸檔不等於重跑、重交或評分。
- **Lab3 只有合成成功，卻說 gate sim 通過。** 分別跑 VCS RTL、`dc_shell -f synthesize.tcl`、VCS gate；`write -format verilog -hierarchy -output ALU_GTECH.v` 在 compile 前，SDF 由獨立 gate bench 的 `$sdf_annotate("ALU.sdf", my_alu)` 啟用。新 run 目錄保留官方 source hash、非零 GTECH count、DC 無 errors、明確的模擬 PASS 與 SDF annotation counts。零 annotation warnings 只限該階段，供應的 DC warnings 保留。
- **Lab4 沒看到 hold violation。** PrimeTime `report_timing` 預設 max/setup，hold 用 `report_constraint -all_violators` 或 coverage。最小週期用候選與鄰近較短週期兩次驗證；uncertainty 設零只是課堂控制，實際違反路徑要驗 hold 修復。課程 tcl 開頭無 design 時可有 `remove_design -all`／SEL-005，需從後續成功讀入及報告辨識。
- **Innovus `IMPFP-7235`／`IMPFP-7237` 互換。** Lab5 的 placement pitch x 0.46、y 0.41，不是 row height。用 `get_snap_grid_info -type placement` 讀 `-pitch_x`／`-pitch_y`／`-origin`，保留 `floorPlan -r` 的 core，將 die 上角調到 placement grid，`floorPlan -b die io core` 一次設好。Site 取 `top.fPlan.rows.site.size_x`，不是 head.sites 的第一個 corner。用 `dbGet -p2 top.insts.cell.name RF2SH64x16` 找 SRAM，25.1 用 `dbSet $inst.pStatus fixed`。需圖時 gups 的課程 Innovus 可 `xvfb-run -a innovus -files <tcl>` + `gui_dump_picture`；DVLab 的舊實測缺 64-bit libXp.so.6，i386 套件不能補。
- **以為 MMMC min corner 全是 −40°C。** 課程 kit 的 SRAM fast lib 是 `RF2SH64x16_fast@0C_syn.lib`（`nom_temperature 0.000`、1.32 V），std cell `fast.lib` 與 IO `tpz013g3lt` 是 −40°C，所以 min delay corner 混了溫度；130 nm 下越冷越快，SRAM 路徑的 hold 略偏樂觀。kit 目錄只有 slow／typical／fast@0C 三個 SRAM lib，沒有 −40°C 版，原因未查證，別說成「compiler 只提供 0°C」。
- **多工作共用 ADFP，終端突然收到亂碼或停住。** 鍵盤送到同一 Guacamole 的前景視窗。先用既有 owner 的共享鎖、確認 target terminal 並通知其他同時作業者。取消持鎖指令可能留下無 PID 的鎖，先找 owner 核對或回收，勿把別人的終端當可關閉。新 terminal 為 tcsh，需 `cb` 再進 bash；下載失敗時先分段讀回必要輸出。COOL 已提交要讀回 receipt 和下載同一份檔案，是否需要繳交以本次抽查與規格為準。
- **Innovus 照講義開 Timing Driven 繞線就停在 NREX-87。** 課程 mmmc 的 RC corner 在 ADFP 20.15 和 gups 25.1 上都會讓 NanoRoute 的 in-route extraction 報 "Inconsistent techfiles"，只開 timing-driven（SI 關掉）也一樣。照講義的退路關掉 Timing/SI Driven，post-route 用 `setExtractRCMode -engine postRoute -effortLevel low`，optDesign 仍能把 setup/hold 修到正值。25.1 的 `ccopt_design` 會拒絕 PODv2 DB，要改用 `clock_opt_design`。Lab7 腳本與兩台機器的結果在 CVSD2026 repo 的 `lab7/`。
- **解釋 Lab7 結果前沒先數實物。** Clock Tree Debugger 那串主幹 buffer，是因為產生的 `ccopt.spec` 帶有 `target_insertion_delay 2.000`（等於 pre-CTS 的 `set_clock_latency 2`）。但 CTS 用的 SDC 已刪掉 latency，所以 2.000 的來源未查證；要先讀 spec 和 `out/cts_trees.rpt`（gups：21 buffer、depth 7、16 leaf net），不要直接推論。gups 的繞線一開始 antenna 就是 0，`CHIP_pr.v` 裡 `ANTENNA` 0 顆、`TIEHI` 3 顆（都在 SRAM BIST）。說「有插二極體」之前，要先 `grep -cE '^\s*ANTENNA\s'` 數過。SRAM pin 缺 `ANTENNAGATEAREA`（IMPLF-200），所以 antenna 0 不包含這些 pin。

[Lab3 原始驗證與繳交](https://github.com/swear01/agent-memory/blob/54da0f0adfdb3dacb3bca59a729b12975d44ec9b/projects/ntu-cvsd-adfp/lab3-closeout.md) · [Lab4](https://github.com/swear01/agent-memory/blob/54da0f0adfdb3dacb3bca59a729b12975d44ec9b/projects/ntu-cvsd-adfp/lab4-closeout.md) · [Lab5](https://github.com/swear01/agent-memory/blob/54da0f0adfdb3dacb3bca59a729b12975d44ec9b/projects/ntu-cvsd-adfp/lab5-closeout.md)

[Lab1／Lab2 來源與繳交驗證](https://github.com/swear01/agent-memory/blob/f4e2dfbea776667f5b468d76c07353fb4e0977a4/projects/ntu-cvsd-adfp/lab-archive.md)
