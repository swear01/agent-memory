---
title: "簽核與交件的假通過：合成少一大塊、SDF 用到 typical、凍結 DB 帶著 ECO 設定、空報告、SDFCOM_NL"
scope: domains/eda
status: active
updated: 2026-12-28
tags: [PrimeTime, SDF, SDFCOM_NL, VCS, Design Compiler, Innovus, freeze, signoff, package, sha256]
---

自寫的彙整腳本印出 PASS，實際上該項有問題。下面每一條都發生過。

- **RTL 模擬全對，合成網表少一大塊。** 模擬器接受帶參數的模組實例，`read_file` 式的合成流程沒有接上。合成後先比總面積、flop 數和 macro 數，差太多就拒收。RTL 驗證也加一步讓 DC 實際讀入並 link。
- **gate sim 沒指定延遲模式，跑的是 typical。** 從編譯與 annotation log 證明用的是 max，沒有證據就判失敗。
- **凍結的資料庫帶著編輯時的設定。** 做 ECO 時把 clock uncertainty 設 0，並加了 256 條 `set_max_capacitance`，存檔後還在。凍結前把 DB 內存的約束檔去掉標頭，逐行和前一版比對，只准週期不同。
- **匯出的檢查報告是空的。** 資料夾裡有從舊版複製來的唯讀檔，工具寫不進去。報告要檢查非空和完成標記。
- **手動修改的數量用指令去數，數字會錯。** 放置合法化時工具會順手移動別的 cell。報告裡「換了幾顆、移了幾顆」要用修改前後的 DB 或網表比對。移動距離也要先講好用直線還是 x+y。

## 工具訊息

- VCS 的 `SDFCOM_NL` 是 SDF 負 timing 限制的警告。用 `+sdfverbose` 依類別與總數另行報告，不屏蔽、不改製程庫或負值。
- PrimeTime 的 tcl 開頭還沒有 design 時，`remove_design -all` 可能報 SEL-005；從後續是否成功讀入來判斷。

## 在另一台機器重建並核對交件包

- 重跑的網表、SDF 和報告應該相同，只有日期、主機這類標頭不同。
- 存出來的二進位資料庫不能逐位元比，交件沿用原本打包的那份。
- 雜湊基準要用打包後的 RTL。打包會刪註解或除錯碼時，先在自己的機器用刪過的版本重跑合成。
- 時序違規警告（如 `TFIPC`）要計數並和自己機器的結果比，不要直接忽略。

相關：[eda batch job verdict and cleanup](eda-batch-job-verdict-and-cleanup.md)、[gate sim after dc pitfalls](gate-sim-after-dc-pitfalls.md)、[gate level sdf sim debug](gate-level-sdf-sim-debug.md)
