---
title: CVSD SCE 的 DC 參數化 RTL 匯入
scope: projects/cvsd-final-sce
status: verified
updated: 2026-12-05
---

# CVSD SCE 的 DC 參數化 RTL 匯入

把 SCE255 的多模組 SystemVerilog 接入 `02_SYN` 時，DC Y-2026.03 的 `read_file -format sverilog` 雖然印出 Presto 成功，`elaborate SCE` 仍報 `LBR-0`，`link` 再報 `sce255_banks`、`sce255_compact63_write` 未解析（`LBR-1`、`LINK-5`）。直接讓該腳本跑完可能留下少了實體 SRAM 的網表，DC 腳本錯誤也可能伴隨 shell exit 0。

以同一份 file list 執行 `define_design_lib WORK -path ./work`、`analyze -format sverilog flist.sv`、`elaborate SCE`、`current_design SCE`、`link`。為 `g4_book.svh` 提供 include 搜尋路徑，並定義 `SYNTHESIS` 排除觀測用斷言。檢查每步成功及 `get_cells -hierarchical -filter {ref_name == sram_1024x8_t13}` 的數量。SCE279 的 SCE255 `4df8e6c` 在同版 DC 重跑後，兩個參數化實例皆展開，link 確認 24 顆原名原版 SRAM。保留原 `slow.db`、`_slow_syn.db`、SDC 和 compile pass，並在批次退出時檢查 mapped netlist、DDC 和 SDF 都有內容。

DC Y-2026.03 的 Presto 也會拒絕 SystemVerilog 輸入的 `tri0`／`tri1`（`VER-181`／`VER-182`）。先核對正式 top 的端口皆有明確驅動，再把對應宣告改為 `wire`。有獨立測台借用 pull 預設時，改在測台接原常值。CVSD SCE 的 CAP/G4 rewind 預設為 0，G4 trace permit 預設為全 1。以相同 source runner 對原版與調整版逐拍核對；SCE290 的 `201d01c` 完成 24 SRAM link，`1b58052` 的兩版 TA PAT2／PAT5 與逐拍事件也完全一致。相關修正可由 CVSD SCE 的 `9f3af7f` 查閱。

整機 DC 起跑前同時查遠端執行帳號的 `ulimit -Hv` 和 `/proc/meminfo` 的 `MemAvailable`。SCE294 在 Zeus 的 SSH 執行環境驗到 16000000 KiB 的 hard address-space limit。工具在約 13238 MiB allocated 處報 out of memory，主機仍有充足可用 RAM。用實際執行帳號核對 `/proc/<pid>/limits` 的 `Max address space`，再選當時位址空間上限與可用記憶體均足夠的主機，以同一份輸入與設定重跑。

局部 RTL 等價證明要從封版與候選的實際前處理輸出擷取兩側，分別核對合成與模擬的 defines。遇到同檔先 define 再 undef 的選項，直接擷取原始檔中的函式可能證到停用分支。DC 完成後逐條核對約束回傳值與目標物件。SCE384 的 threshold 原型雖跑完 25 個 compile，但 tlr 暫存器被消去，set_dont_retime 回 CMD-036，該版作廢。後續 FIFO 原型確認 elaboration 有 32 位 tlr、命令回 1，再以實際生效的 FIFO 驗 reset、歸納與四值停頓，並核對三個資料讀端的 valid 遮罩。[SCE384 稽核紀錄](https://github.com/swear01/cvsd-final-sce/commit/446285ae)
