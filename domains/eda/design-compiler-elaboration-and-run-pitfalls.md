---
title: "Design Compiler：LBR-0／LINK-5 匯入失敗、DCSH-1 啟動失敗、啟動後卡住沒有 banner、約束沒套上、記憶體與先寫 netlist"
scope: domains/eda
status: verified
updated: 2026-12-28
tags: [design-compiler, LBR-0, LINK-5, DCSH-1, VER-181, CMD-036, UID-101, OOM, checkpoint]
---

實測版本 DC Y-2026.03。

## 匯入與約束

- 多模組參數化 SystemVerilog 用 `read_file` 時，Presto 印成功，但 `elaborate` 報 `LBR-0`、`link` 報 `LBR-1`／`LINK-5`，腳本仍可能 exit 0 並產出缺 macro 的 netlist。改用 `define_design_lib WORK -path ./work`、`analyze -format sverilog <filelist>`、`elaborate <top>`、`current_design`、`link`，再數 macro instance。
- SystemVerilog 的 `tri0`／`tri1` 被拒（`VER-181`／`VER-182`）。確認正式 top 的 port 都有明確驅動後改 `wire`；依賴 pull 預設值的測台改在測台接常值。
- 約束要逐條看回傳值與目標物件。目標暫存器被最佳化掉時 `set_dont_retime` 回 `CMD-036`，整批 compile 仍照跑。

## 啟動失敗

`Design Compiler is not enabled. (DCSH-1)` 有多種原因，訊息相同：

- **搶不到 license：** 過幾分鐘重送。排程應重試，不要記成設計失敗。
- **環境腳本讀到呼叫者的位置參數：** Bash 的 `source` 不帶參數會沿用 `$1`，環境腳本把它當成工具版本。用 `T=$1; set --; source <env>.sh`。
- **主機沒有 `/bin/csh`：** log 有 `/bin/csh: bad interpreter`。有一處因此失敗，另一處成功的 run 也有這行，所以先和成功的 log 比對，再決定要不要補 csh 或換主機。

**啟動後卡住，log 連 banner 都沒有：** 看起來像 license server 掛掉，其實是 `/etc/resolv.conf` 最前面的 DNS 連不到，工具反覆查自己的 hostname。沒有 root 時，在環境腳本設 `RES_OPTIONS="timeout:1 attempts:1"`，仍要約 190 秒但能啟動。確認批次腳本真的會讀那個環境檔。

## 記憶體與長時間執行

- `out of memory` 但主機 RAM 充足：查實際執行帳號的 `ulimit -Hv` 與 `/proc/<pid>/limits` 的 `Max address space`。
- 執行中才在 Tcl 尾端補 `report_timing` 不會生效；`dc_shell -f` 在開頭就讀完整份檔案。報告、DDC、netlist 的輸出要在起跑前寫好。
- **最後一次 compile 後先寫 mapped Verilog 和帶約束的 DDC，再跑報表 Tcl。** 報表 Tcl 假設每個 leaf cell 都有 `area` 屬性時會以 `UID-101` 中止；只剩分析庫和 SVF 就救不回那次的 netlist。有 DDC，報表可以脫離合成重跑。
- 授權中斷、逾時和未 mapping 會看似正常，見 [假的 0 violation](design-compiler-false-clean-and-closure-lottery.md)。

## 核對結果

- 同一份 `syn.tcl` 面積不同：先看 log 是 `dc_shell` 還是 `dcnxt_shell`。小差異怎麼判斷見 [DC 面積微調](dc-evaluating-small-area-changes.md)。
- log 裡某模組出現幾千次 mapping 紀錄，不代表硬體有幾千份。看 elaborate 後的 `report_reference -hierarchy`。compile 內部統計的 dont-touch 數也只是內部計數，要逐 cell 查 `dont_touch` 屬性。
- 做等價證明時從實際前處理後的輸出取兩側；同一檔先 define 再 undef 的選項，直接擷取原始碼可能證到停用分支。
- 用 multicycle 放寬某段路徑，只能找出時序壓力在哪，不能預估改 RTL 後的面積。用 `read_ddc` 匯出 cell 名稱、ref、area，依名稱群組與 ref family 做差。
