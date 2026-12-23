---
title: CVSD SCE TA COOL 裁示：reset、I/O 與 APR 約束
scope: projects/cvsd-final-sce
status: verified
created: 2026-12-18
updated: 2026-12-24
tags: [ta, cool, reset, io, apr, sdc, rtl]
---

來源：NTU COOL course 62338，[Final Project] Discussion topic 544882；統整公告 559221。

## Reset 與 I/O

- **Reset 不可延遲**：`i_rst` 不得先打一拍暫存再分發，I/O 行為和拍數相同也不豁免（#998745 A113、#998747 A118、#999239 A132、#999362 A137）。可以由 `i_rst` 直接 reset 的 FSM 在放開後跑初始化階段，控制訊號可 pipeline（#999369 A138-2、#999700）。
- **`o_in_ready` 和 `o_out_valid` 都要在 reset 期間 `i_clk` 第 2 個正緣前變 0**（#999241 A133、#1000301 A162）。只監看 `o_in_ready` 不夠。
- **`o_out_valid` 到第 2 個 reset 正緣仍為 X，第 3 個才為 0。** RTL@10 ns 與 post@1.600 皆然（v23.2，RTL 216bd7e9，交件 v3，PAT0 實測）。`rq_*`／`rqx` 是 `i_rst` 的暫存複本，APR 後合併成 `r370_xrq_reg`。v4（分支 `v4-direct-reset`）已修正上述問題，monitor 實測兩個輸出在第一個 reset 正緣後都為 0。

## APR 與交件

- 暫時約束也不得改 1 ns I/O delay（#999695 A143）；`set_min_delay` 要證明比原 hold 嚴（#999858 A154）。`write_sdf` 不得加 `-interconn nooutport`／`-exclude_disabled_arcs`。
- APR 不得加 dummy load 調 duty（#1000298 A161）；signal pin 必須擺放（#999851 A152）；`verifyConnectivity -type all` 不加 `-noAntenna`（#1000302）。
- 評分在 ADFP 進行，TA 強烈建議在 ADFP 重跑流程（#1000312 A165）。
- `PERIOD` 只能是 0.02 ns 的倍數，`I_DELAY` 維持 1 ns（公告 559221）。訂目標週期前先核對，1.55 這類值不合法。
- 佈線後可用 Innovus ECO 換成邏輯等價的 cell，不限於插 buffer 或改尺寸；網表與 SDF 須由 Innovus 直接匯出（#995132）。clock buffer 可用 `ecoChangeCell` 換等價 buffer，STA 要用實際時脈波形（#1001682）。條文只寫 buffer，套用到 clock inverter 是我們的解讀。
- **合成與 APR 腳本、原始工具 log 和中間檔要留到評分結束**（#1001154）。清理前先把 log 存進長期目錄；`/var/tmp` 會自動刪掉 30 天沒動的檔案。
- **ADFP 上別的同學能複製繳交檔。** 放好後把壓縮檔設成 700、家目錄設成 711（公告 552223、553116），並用 `stat` 讀回；列入每次繳交的步驟。
