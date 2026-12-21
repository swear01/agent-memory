---
title: GUPS U18 教材的 PDK 與 Innovus 流程注意事項
scope: machines/gups
status: active
created: 2026-12-22
updated: 2026-12-22
tags: [gups, innovus, u18, pdk, tutorial]
---

教 U18 Innovus 教材時，以下情況容易踩到。先確認 PDK 與流程設定，再判斷結果是否可信。

## PDK 與 DFT/ICG 辨識

- PDK 為 `<remote-home>/PDK/CBDK018_UMC_Faraday_v1.2`，只有 FSA0M_A GENERIC_CORE + T33 IO，無多 Vt／多 track。Wireload 預設 `G5K`。
- 辨識 scan flop 以 liberty 的 `test_cell` 為準（例如 QDFZN、`*DFZ*`、`DBZ*`、`JKZ*`）。沒做 DFT 時 Genus 也可能以它吸收 enable mux，應加入教學 dont_use。
- `GCKET*` 是 ICG，cell family 查 vendor DataBook。

## Hold 與 density

- UART 的寬鬆 setup 不代表 hold 沒問題。看 fast corner，測 `clock_opt_design` 和 `route_design` 後的 `opt_design -post_cts/-post_route -hold`。
- 過密 floorplan 會出現 `Stopping hold fixing due to density exceeding max design density 95.000%`，代表實驗應保留足夠插 cell 空間。
- Density 由 site/row 量化。核對 `get_db designs .core_bbox` 和實際 core area。

## CTS 與 routing 層

- CTS 可以在小 design 用 port 直驅而插零 buffer。檢查 `report_clock_trees -summary`、`report_skew_groups -summary`。課堂測試可用 `set_db cts_max_fanout 16` 觀察 buffer 插入。
- 限制 `design_top_routing_layer` 要在 CTS 前做；若到 routing 才限制，可能遇到 `NRDB-2276`。
- 這個 UART 限 metal3 可跑完。metal2 在 Innovus 25.1 的 CTS 曾出現 `eGR Steiner is invalid`。

## 拿掉 route_special 與 multi-cut

- 拿掉 `route_special` 時，power plan 的 `check_drc`、`check_power_vias` 仍可能通過。routing step 要加 `check_connectivity` 才能發現未連接的端點。
- Route 後預設 multi-cut swap，要看 `report_route -multi_cut`。提高 detail multi-cut effort 不一定改結果；要隔離 swap 時用 `set_db route_design_detail_post_route_swap_via none`。
- 同一 session 再 read DB 可能出現 `IMPIMEX-7031`，重開後從 checkpoint 續跑。

## Checkpoint 與 resume

- 專案例用 `resume_from <上一步>` 讀 `ckpt/<step>.enc`。
- 重跑實驗會覆寫 checkpoint，後續數據就會變成由實驗版算。重開 Innovus 並按預設重跑該步，或把 lab checkpoints 分開放。
- 缺 checkpoint 報 `IMPIMEX-7331`；init 後重新 source init 的 read_mmmc 會報 `IMPSE-110`。相對路徑錯誤時，先核對是否在 `run/` 目錄執行。

## Phantom GDS 與 Calibre

- Phantom GDS 只有 M1 和文字。Calibre 只測到相應的 routing/via，需 PO1 AND DIFF 的 antenna 0 不代表真實 cell／製程 signoff。
- 官方 deck 在老師下載的 FDK `UM180FDKMFC00000OA_B02.tar.gz` 的 `Calibre/DRC/`，不在 CBDK。
- 小區塊教學若排除 METAL_DENSITY／DIFFUSION_DENSITY／RF_RULES，要明確標示這不是全晶片檢查。

## 教學 UART RX 的計時

- RX 的 counter 每 bit 實際跑 N+1 個 cycle。50 MHz 到 5 Mbaud 的誤差可累積超過半 bit。
- TB 在 stop bit 後只等 1 µs，會造成人為的不對稱。不能把這樣的結果當作真實 baud 容忍度。
