---
title: "Gate-level／SDF 模擬：先分辨 X、時序或測試環境，以及 SDF 匯出"
scope: domains/eda
status: verified
updated: 2026-12-28
---

# Gate-level／SDF 模擬：先分辨 X、時序或測試環境，以及 SDF 匯出

適用情境：RTL 通過，但 gate-level 或 post-APR 模擬沒輸出、卡死或冒 timing violation。先用這份分類，再看對應的筆記：

- [gate level sdf sim debug reset x](gate-level-sdf-sim-debug-reset-x.md)：reset 後 X 清不掉、換一份 netlist 就卡死。
- [gate level sdf sim debug clock gate latch](gate-level-sdf-sim-debug-clock-gate-latch.md)：clock gate 延遲、大量 `$width`、latch 的 setup violation。
- [gate level sdf sim debug sta mismatch](gate-level-sdf-sim-debug-sta-mismatch.md)：STA 乾淨、模擬卻差幾 ps，以及 0 violation 但結果錯。

## 分類與容易判錯的地方

- 同一份 netlist 和 SDF：週期放寬約兩倍仍卡在同一處，就是 X 或功能問題；零延遲（`+notimingcheck +nospecify`）也卡住就不是時序。
- 目標週期加 `+notimingcheck` 仍出現 X，不代表 RTL 有錯：資料太晚到會讓 FF 抓錯值，之後傳成控制訊號的 X。放寬週期後輸出正確才歸為時序。
- 上百到上萬個 setup violation 也可能全由 X 造成。用 `+vcs+initreg+0` 把 flop 初值設 0 再跑，違規歸零就證明時序乾淨。這個選項編譯時要先啟用、執行時再給值；放錯位置時模擬根本沒跑，「0 違規」是假的，要先確認 log 有 PASS 和拍數。這只是診斷，交付版不設初值也要 0 違規。
- 違規端點清單要取自完整模擬的 log。短波形會漏掉只出現一次的 FF，照短清單修完仍會失敗。

## 先排除測試環境

- **testbench 剛好在 clock edge 改輸入或放開 reset。** 合成後 netlist 通過、layout netlist 卻失敗，或好的 netlist 冒出數十個違規。testbench 要和 SDC 的 `set_input_delay` 一致，在 edge 之後才換輸入。
- repo 裡的 testbench 可能比主辦方現行版舊，先比 hash。模擬器執行檔有快取時，cache key 要包含 testbench。
- **突然湧出大量 violation，先查 define。** filelist 最後一行沒有換行，腳本再 append 時兩行會黏在一起，`+define+GATE` 失效、SDF 沒載入。
- testbench 可能寫死舊的 SDF 路徑。從 compile log 的 `SDF file:` 確認實際標註哪一份（標錯檔的症狀像電路全壞：0 輸出、0 violation、timeout）。
- 沒有自己 `timescale` 的 netlist 會沿用 filelist 前一個檔的精度。把 1 ps 的監測檔排在前面，原本的 10 ps 模擬就變成 1 ps。正式檢查用官方的檔案順序。
- iverilog 過、VCS 的 RTL 模擬卻讀出全 0：SRAM model 的 timing check 會被零延遲的控制訊號觸發。只在 RTL 階段加 `+notimingcheck`。
- 沒標 SDF 卻開著 timing check，或週期低於 macro 下限，log 可長到數十至數百 GB 並塞滿磁碟。純功能模擬加 `+notimingcheck +nospecify`，每個案例的 log 設上限，量測用的行另寫檔案。

## 宣告週期和實際週期

testbench 用 `#(PERIOD/2.0)` 、精度 10 ps 時，宣告 1.770 到 1.780 ns 是同一個波形。找最短週期時，原始 testbench 看驗收結果，1 ps 精度的副本看真實極限，兩個數字分開報。接近 macro 最小 pulse 時用 monitor 量實際 high／low。

## SDF 匯出與重現

- SI-aware delay 隨 clock period 改變。用申報週期匯出，並記下 `getDelayCalMode -SIAware`。
- `saveDesign` 之後又做 RC extraction 或 timing 才寫的 SDF，曾和重匯的有少數 entry 不同，成因未查明。交付前在另一個 process restore 交付 DB 重匯，去掉 `DATE` 後比對。
- filler／PG 收尾會重算 delay（一次收尾改了兩千多個值）。收尾前的模擬只能篩選，判定要用交付的 netlist 和 SDF。
- 最後一步換了 cell（例如為未用的 QN 換 master）後可能才出現 setup/hold。比對前後 netlist 的 launch CK→Q。
- 重新 `write_sdf` 時若 macro 的 library 路徑錯，SDF 缺 macro 的 timing，模擬套用 model 預設的最小脈寬，每拍都報違規。匯出前確認每顆 macro 都連到 library。

私人細節：用 qmd.sh --private 搜尋「post-sim SDF reset X」
