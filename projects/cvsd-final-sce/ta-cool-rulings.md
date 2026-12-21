---
title: CVSD SCE 期末 TA COOL 裁示
scope: projects/cvsd-final-sce
status: verified
updated: 2026-12-22
---

來源：NTU COOL course 62338，[Final Project] Discussion topic 544882。Q19 尚未有 TA 回覆。

- 1K SRAM：原檔案不修改；top-level 繞線與 via 接在 GDS 實際位置（LEF +(8,8)）。這樣接時 SCE.conn.rpt 列出 SRAM pin unconnected 是可接受的。只能用原 LEF，可以加 blockage 擋住 M4／VIA3／VIA4（#983539、#984078 Q16-ii、#982453 Q9）。
- LVS 看繳交的 SCE.conn.rpt 和 SCE.geom.rpt，沒提到 TA 會跑 ICV。die 取 Innovus summaryReport 的 die area（Q16-i/iii）。
- 所有模擬（含隱藏 PAT7）都用申報的 POST-SIM 週期；POST-SIM 週期可以比 SDC CYCLE 短，只要功能正確（#983557 Q13/Q15）。setup／hold 只看 slow corner（Q17）。
- SDC 和 APR 只能改 CYCLE；syn.tcl 只能改 compile 指令；clock uncertainty 維持原值；post-CTS 可以拿掉 set_clock_latency 和 set_ideal_network。
- cell：手刻 ICG（TLATNCAX*）可以；一般 std cell 可以 instantiate；RF*、RFRD*、TIEHI、TIELO 是 dont_use，常數用 tie insertion；FF 原則上用 posedge。latch 儲存沒有人問過。
- PAT6 是 8–31 seams，PAT7 是 32 seams，都基於 IMG02（188×128）。TB 的 posedge race 已由 TA 更新（#981740 Q4）。
- Spec v2 (COOL file 10691024, sha 89edb0d4...) only removed p.28 "core area is used for grading"; score uses APR die area.
- 1K SRAM 的 GDS VDD/VSS ring 會超出原廠 stock LEF 邊界（+8/+8 offset），router 看不到它們，NanoRoute 會把訊號繞過它們。這造成只有 ICV 抓得到、Innovus geom 抓不到的 VDD/VSS-to-signal short。修法：對每顆 macro 的 8 個 PG band，從原始 GDS 加上 signal-only M3/M4 與 cut keepout。ICV short 檢查須保留為必要的內部關卡。
- Reset、I/O 與 APR 的裁示見 [reset、I/O 與 APR 裁示](ta-cool-rulings-reset-io-apr.md)。
