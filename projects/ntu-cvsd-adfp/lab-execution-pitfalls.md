---
title: CVSD Lab 的 ADFP 存取、SDF／gate sim 與 PrimeTime 陷阱
scope: projects/ntu-cvsd-adfp
status: verified
updated: 2026-12-23
---

## 找不到獨立的 ADFP Lab，或擔心用了錯的 VM

- 先查 COOL 作業列表與[本次公告](https://cool.ntu.edu.tw/courses/62338/discussion_topics/556675)。只看編號 Lab 或教材會漏掉。
- 115-1 全班須在 ADFP workstation 使用指定製程合成，交面積、時序和閘級模擬截圖。
- 先按[帳號公告](https://cool.ntu.edu.tw/courses/62338/discussion_topics/528541)核對校信配發的個人帳號、課程入口、遠端提示字元與 home，再核對實際載入的合成庫和模擬庫。

## 115-1 CVSD 固定 VM

- 依[NTU ADFP Discord → bug-or-question → 登入異常，助教原文](https://discord.com/channels/1479435744844976230/1578031408557850664/1580971438196654170)：Guacamole 展開課程群組，依 cvsd-NNN 帳號尾數 1–9 選同號 cvsd-VM，0 選 VM-10。
- 本使用者選 cvsd-VM-2，先核對 hostname 再開工。
- 舊 115-1-cvsd 入口僅過渡保留，勿從最近使用的共用入口進去。
- /share1 共用，檔案可見不能判斷 VM。
- 每人 24 GB、16 核。Innovus 的 setMultiCpuUsage -localCpu 設 16 以內，不要並跑多個 APR。
- 背景程序留在原 VM，登出後仍計入限額。
- 遵守課程與平台資料限制，不把帳密、製程檔或工作站畫面存入共享記憶。

## nohup 背景執行，終端斷線後 dc_shell 或 simv 仍中斷

- 症狀：log 結尾是 `Received Signal 1`／`Process terminated by hangup`，或模擬停在中途、沒有 PASS。Guacamole 終端關閉會送 SIGHUP，EDA 工具自己處理該訊號，`nohup` 擋不住。
- 用 `setsid nohup bash <script> > /dev/null 2>&1 < /dev/null &` 啟動。2026-12-22 實測再次斷線後仍跑完。

## Guacamole 顯示等待或選檔後找不到輸入

- 專用 Chromium 的畫面與視窗文字不同步時，重開該入口，並確認 XFCE 和終端實際回應。
- 先從側欄開啟個人 home 裝置，確認當前目錄再上傳；核對遠端清單或終端。
- 若輸入法攔截或快捷鍵打成字母，先確認英文輸入和前景，改傳短檔名腳本，在 cb 環境用短指令執行。

## 多人共用 ADFP，終端突然收到亂碼或停住

- 鍵盤送到同一 Guacamole 的前景視窗。先用既有 owner 的共享鎖、確認 target terminal，並通知其他同時作業者。
- 取消持鎖指令可能留下沒有 PID 的鎖。先找 owner 核對或回收，勿把別人的終端當成可關閉。
- 新 terminal 是 tcsh，需 `cb` 再進 bash。
- Guacamole 可上傳、可列目錄，但讀檔（連小文字檔）都沒有資料。規劃時當成檔案帶不出來：檢查在 VM 上跑完，結果寫成短文字從畫面讀，不要另找通道。
- COOL 已提交要讀回 receipt 和下載同一份檔案；是否需要繳交，以本次抽查與規格為準。

## 忽略規則刪到 Lab1／Lab2 必要輸入，或歸檔時覆蓋已交 PDF

- Git 要留英文頂層 Lab 目錄，以及重跑必需的 source、bench、filelist、reference。
- 老師提供的 `Lab2_alu_s.v`／`Lab2_alu_s.sdf` 與 Lab1 標準答案 `program_out.txt` 要保留。
- 製程 library 只保留引用，不存大 FSDB/VCD、工具 binary 或 cache。
- Drive 各 Lab 分 `materials/`、`submission/`、`evidence/`，並用 SHA256SUMS 核原始 PDF、回條與必要證據。
- 舊 `verify_adfp.sh` 依賴指定 home 輸入與固定日期目錄，先讀 README。
- 歸檔不等於重跑、重交或評分。

## Lab3 只有合成成功，卻說 gate sim 通過

- 分別跑 VCS RTL、`dc_shell -f synthesize.tcl`、VCS gate。
- `write -format verilog -hierarchy -output ALU_GTECH.v` 在 compile 前執行。SDF 由獨立 gate bench 的 `$sdf_annotate("ALU.sdf", my_alu)` 啟用。
- 新 run 目錄要保留官方 source hash、非零 GTECH count、DC 無 errors、明確的模擬 PASS，以及 SDF annotation counts。
- 零 annotation warnings 只限該階段；供應的 DC warnings 要保留。

## VCS 功能通過仍有 SDFCOM_NL

- 115-1 Lab 3 ALU 換 N16 後，SDF 2.1 與 3.0 都觀察到負 recovery 限制警告。
- 用 `+sdfverbose` 核對警告類別與總數、SDF TIMINGCHECK，以及模型對應檢查。
- 功能、setup slack、標註錯誤與警告要分開報告。
- 正 slack 不能當成 reset 檢查通過；也不要把自訂的零警告檢查當成助教要求。
- 不得以屏蔽警告、改製程庫或改掉負值來宣稱已解決。

## Lab4 沒看到 hold violation

- PrimeTime `report_timing` 預設 max/setup。Hold 要用 `report_constraint -all_violators` 或 coverage。
- 最小週期用候選與鄰近較短週期兩次驗證。
- uncertainty 設為零只是課堂控制；實際違反路徑要驗 hold 修復。
- 課程 tcl 開頭若沒有 design，可能出現 `remove_design -all`／SEL-005；需從後續成功讀入及報告辨識。
