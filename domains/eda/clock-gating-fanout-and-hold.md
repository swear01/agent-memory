---
title: "合成網表有 clock gate：DC 報時序乾淨，SDF gate sim 卻全 X、hold 錯或卡死"
scope: domains/eda
status: active
updated: 2026-12-28
tags: [clock-gating, ICG, fanout, hold, ideal-clock, set_propagated_clock, SDF, design-compiler]
---

# 合成網表有 clock gate：STA 乾淨，SDF gate sim 失敗

適用：還沒做 CTS，直接拿 DC 的 netlist 和 SDF 開 timing check 跑模擬。APR 後的網表有時脈樹，可能正常。數字來自 0.13 µm 級的庫。

## 原因

合成把 clock 當 ideal，不會替 gated clock 加 buffer；SDF 卻帶著 ICG 的真實延遲。

- **輸出全 X 或卡死，可能沒有任何 violation 訊息：** 一顆 ICG 推太多 flop，延遲比 clock 高電位還長，脈衝被吃掉。最小尺寸的 ICG 推數百顆就可能如此。把 ICG 延遲改成 0 後全過，就不是邏輯錯。
- **沒閘控 → 有閘控：** hold 競爭。capture 晚 0.1–0.5 ns，放寬週期無效。負載不同的兩群 gated flop 互傳資料也會。
- **有閘控 → 沒閘控：** launch 變晚，少掉同樣一段 setup。放寬模擬週期可解，所以 gate sim 的週期常要比合成長。

## 先查

1. 在 DC 裡暫時 `set_propagated_clock`，或用 PrimeTime 讀 SDF，列出 gated 相關路徑的 setup 與 hold。違規清完再跑模擬。理想時脈下的 hold 數字正負都不能當結論。
2. 開著 timing check 並加壓力測資。公開 pattern 只碰到 2 條 path，實際約 35 個 endpoint 嚴重到看得見。帶 `+notimingcheck` 的結果只能證明功能。
3. 合成網表的模擬沒有全過、violation 沒歸零之前，不要開 APR。

## 修法

- **限制每顆 ICG 的 fanout。** 1024 顆 flop 的小設計實測 ≤ 16 會過，≤ 32 失敗，面積只比不限多約 5%；換庫要重掃。仍餵到長 path 的群組不要 gate。
- **只對「沒閘控 → 有閘控」設 hold 下限。** 合成最後設 `set_min_delay`（大於實測的 ICG 延遲差），只做 hold 修正，寫 SDC 前移除。補 20 條路徑、面積幾乎不變，331 個案例全過。套到全部 flop 會多約 41k µm²。只有一兩條違例時，`insert_buffer` 插一顆延遲元件就夠。
- **讓發送端也經過同型 ICG**，enable 用它原本的載入條件，兩端延遲就相近。64 個端點因此清掉，還省下 enable mux。
- **ICG 已是最大顆、差在 setup：** 增量 compile 輪流用 propagated 與 ideal clock，都不開 retime，第一次兩邊都達標就存檔，寫出前還原成 ideal。關鍵 path 需要 retime 時會來回擺盪，無效。先確認流程規則允許合成腳本改 clock 設定。
- 無效：把出事的暫存器逐個加進 `set_clock_gating_objects -exclude`（每次重跑換一批）；RTL 手放 delay cell 而沒有保護（會被刪）；全部 ICG 縮小（兩千多個端點 hold 違規）。

## ICG 的型別與結構

- `set_clock_gating_style -control_point before` 會選帶 scan 腳的 ICG，即使該 cell 設了 `dont_use`。不需要 test 腳時用 `-control_point none` 並明確指定 cell，再從網表清點型別。要換大小，在 compile 後對 instance 用 `size_cell`。
- 手工加 clock gating 前先跑 `report_clock_gating`，`compile -gate_clock` 可能已涵蓋幾乎所有暫存器。
- **用 Tcl 搬 ICG 後，零延遲 gate sim 也錯：** DC 把一顆 ICG 疊在另一顆下面，它的 enable 只剩局部條件，改接到 root clock 就丟掉外層條件。只搬直接接在 root clock 上的 ICG；要拆上層時，子 ICG 的 enable 改成「上層 enable AND 自己的 enable」。`remove_clock_gating` 拆上層的結果很差。RTL 一改，巢狀方式和 instance 名稱就可能變，腳本要檢查結構。
- CCOpt 合併 ICG 後會留下空的 wrapper module，LVS 因此多出不匹配的 instance。寫出網表前刪掉。

相關：[enable 的 setup](clock-gate-enable-setup-wall.md)、[gate level sdf sim debug](gate-level-sdf-sim-debug.md)、[gate sim after dc pitfalls](gate-sim-after-dc-pitfalls.md)
