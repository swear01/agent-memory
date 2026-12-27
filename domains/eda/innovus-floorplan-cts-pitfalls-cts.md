---
title: "Innovus CTS：insertion delay、I/O latency、fence 與 clock gate 的陷阱"
scope: domains/eda
tool: innovus
status: verified
updated: 2026-12-28
---

# Innovus CTS：insertion delay、I/O latency、fence 與 clock gate 的陷阱

## 指令與設定

- PODv2 DB 上 `ccopt_design` 被拒或建樹前報 `IMPCCOPT-2440`：改用 `clock_opt_design`。
- `clock_opt_design -cts` 會關掉 datapath optimization 與 useful skew。
- 比較 useful skew effort：先用 `getOptMode -usefulSkewCCOpt` 讀原值，設定後讀回，返回後還原。兩組的 `-usefulSkewPostRoute` 明設成相同值。
- `target_skew` 太小時 CCOpt 會放寬到可行值（`IMPCCOPT-1261`），時脈樹可能和沒改時逐位相同。改設定後先查這個訊息。
- 產生的 `ccopt.spec` 可能帶 `target_insertion_delay`。解釋樹形前先讀 spec 和 tree report。
- 已做完 CTS 才調低 `design_top_routing_layer` 會出 `NRDB-954`，要在 post-place 階段設好。

## 設了 insertion delay 不代表做到

- `set_ccopt_property -pin <ff>/CK insertion_delay <x>`：正值希望提早，負值延後。設定成功、讀回正確，實得常只有要求的一小部分，而且不隨數值單調；工具也可能把對照的 SRAM 一起移走。
- 量繞線並 trim 後的實際 arrival，看目標相對於對照 sink（或全體中位數）的差。用 `all_registers -edge_triggered` 對帳成員數。有 slack 上限的 path dump 只涵蓋部分 launch pin。
- CTS 後追平或變好，繞線後仍可能差上百 ps。任何改動都重抽整棵樹，要重量所有路徑類別。
- 限制整理在 [innovus skew closure feasibility](innovus-skew-closure-feasibility.md)。

## I/O 與 useful skew

- **STA 全過、post-sim 輸入全錯**：useful skew 會加深整棵樹，輸入 flop 的 clock 晚於 testbench 換輸入的時間。檢查：另跑一次輸入時序，clock port 的 source latency 歸零、用 propagated clock，輸入時間照 testbench 設。
  - 要在繞線前就在 input port 後加足 buffer。繞線後才補幾十顆，曾讓快收斂的 DB 掉近 0.4 ns；改讓輸入 flop 提早，繞線後 setup 也可能變差。
- `clock_opt_design` 預設更新 I/O latency，在 clock port 寫入負的 source latency，之後每步沿用，輸出 path 因此比較好看。規則不允許時，CTS 前設 `set_ccopt_property update_io_latency false` 並讀回。
- pre-CTS useful skew 會把 `set_clock_latency` 寫進 place DB。規則限制 SDC 內容時，稽核每一代祖先 DB 與最後匯出的 SDC。
- 輸出時序突然變差而邏輯沒變：比輸出 FF 的 arrival，並找 useful skew 插入的 clone（名稱含 `FE_USKC`）。整個邊界禁用 useful skew 會讓 reg-to-reg 變差更多，先在資料側放大、移近 driver 或加寬輸出線。

## Fence 與 clock gate

- CTS 會解除 fence：flop 跑出去、別的 cell 跑進來，繞線後違例暴增。CTS 後、post-CTS opt 後、繞線後各核對一次成員。只鎖時序有餘裕、輸出短、負載少的 flop，因為被鎖的 flop 不能換大顆。
- ICG enable 路徑違例：暫時給 enable group 約 −60 ps 的 slack adjustment 有效，但 reg2reg 會賠一些；最終 STA 前清掉。全域 ICG cloning 會讓 ICG 數量與密度暴增，不要開。group 的設法見 [innovus post cts wns collapse](innovus-post-cts-wns-collapse.md)。
- 同驅動力的 clock cell 互換後可能出現 open，因為 LEF 腳位不同。重接該 cell 輸入、輸出兩條 net 的 pin access。

相關：[innovus floorplan cts pitfalls](innovus-floorplan-cts-pitfalls.md)、[sram low pulse clock eco](sram-low-pulse-clock-eco.md)

私人細節：用 qmd.sh --private 搜尋「Innovus CTS insertion delay」
