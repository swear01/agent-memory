---
title: "Innovus post-route 收最後幾十 ps setup：ECO 順序"
scope: domains/eda
tool: innovus
status: active
updated: 2026-12-22
---

Post-route setup 只差幾十 ps 時，先選 placement，再做少量手挑的 ECO。不要靠重複的 optDesign 或大範圍 upsizing 收尾。

- 同一個 DB 反覆 `optDesign -postRoute` 會越跑越差。從 −0.022 ns 的 DB 再跑，結果是 −0.05、−0.17、−0.36、−1.83，甚至 −9.7。高密度下 optDesign 的 upsize／buffer 會擠壞 placement 與繞線。
- 大範圍 upsizing ECO 會發散。把整批違規 path 上的 cell 一起放大，輸入電容變大，會拖慢上游的弱 driver（setup 從約 −0.1 惡化到 −0.30／−0.67）。
- 有效的做法是只換關鍵 path 起點的 flop，例如 DFFQ 換成 DFFH 類（clk→Q 較快）。實測 setup 收到 −0.022，hold、DRC、connectivity、antenna 與 post-sim 都乾淨。
- 剩下的幾十 ps 用手挑 ECO 清單：從 timing report 挑出單級特別慢的 XL gate 與 clk→Q 慢的 flop，逐顆執行 `ecoChangeCell -inst I -cell C`，接著 `refinePlace -eco true` 與 `ecoRoute`，再跑 `ecoRoute -fix_drc`、addFiller、檢查與輸出。每顆都要 `catch` 並印出 rc，否則 cell 名稱打錯時看不到。
- 先挑 placement：多個 density／seed 的版本先依 CTS 後的 TNS 排序，再決定對哪一個做 ECO。差距大時，ECO 追不回來。差距仍大時，放大失敗 endpoint 上的 cell 比縮小非關鍵 cell 有效。
- 換成另一版綜合 netlist 要重跑 APR。同一個 floorplan 換 netlist 會得到 −0.24 setup，post-sim 也有上千個 timing violation。
- Setup 與 post-sim 可以不一致。setup −0.022 的 run，post-sim（native SDF）仍為 0 violation。若交付規則要求 setup ≥ 0，post-sim 乾淨不能代替 setup。Innovus STA 要收到 ≥ 0 才停止：−0.001 ns 的版本在 VCS 1 ps 精度的 post-sim 仍有一個 −2 ps setup violation。
- 輸出 path 差幾 ps 時，先看 output driver 離 pin 多遠。移近或 upsize 比改前級有效。
- 新增的 clock tap 若緊貼 flop，會擋住該 flop 的 D pin，留下修不掉的 M2 spacing DRC。把 tap 移開後 DRC 歸零；反覆 `ecoRoute -fix_drc` 沒有用。
- 區域時鐘的低脈寬與資料 setup：在同一 fresh DEF/GDS 與保存的 RCDB 上，用 `set_global report_timing_format {instance arc cell net slew load delay arrival required}` 取低脈寬的 early rise／late fall，以及資料 setup 的 late rise。用原生每級 slew、load 與延遲校準 Liberty 的變更量。單純加速分支源級可修低脈寬，卻把最緊 SRAM 輸入 setup 的估算壓到零附近；同時加可控的獨立主幹負載，實測可讓脈寬與 Q setup 一起轉正。幾何模型曾把候選的低脈寬估為正，原生結果仍約 −20 ps。最後驗收要用新抽取、原約束、完整 setup/hold 與雙角 SDF，不沿用模型數字。

拆出的主題：[[innovus-restored-db-constraints]]（restoreDesign 後的約束）、[[innovus-route-drc-loop-spread]]（DRC 迴圈與擾動）、[[innovus-selected-net-routing]]（指定 net 重繞）、[[innovus-cbdk-130nm-signoff-rc]]（CBDK RC）、[[innovus-filler-eco-spacing]]（filler 與 ECO 搬移的間距）。

相關：[[innovus-physical-check-points]]
