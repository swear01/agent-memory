---
title: Save Design Compiler mapped artifacts before evidence Tcl
scope: domains/eda
status: active
updated: 2026-12-22
---

# Design Compiler 合成後先寫 netlist

- DC process 回傳 0 不代表 mapped Verilog 存在。最後一次 compile 結束後，先寫 mapped Verilog，再跑報表 Tcl。
- 若後續 Tcl 假設每個 leaf cell 都有 `area` 屬性，遇到 `UID-101` 會中止。
- 只剩分析庫和 SVF 的工作目錄，無法重新取得該次的 netlist hash，所以產物要先存好。
- 若之後需要重新產生 timing 報表，保留帶約束的 mapped checkpoint，讓報表可以脫離合成重跑。
- 原生 area 報表可作為共同面積口徑。自訂逐 cell 統計遇到缺失屬性時，記錄 reference，再由原生報表和設計檢查釐清。
- Runner 要同時驗證完成標誌、netlist 檔案和 checksum，並保留 process exit code，便於區分合成、Tcl 報表和產物檢查各自在哪一步結束。
