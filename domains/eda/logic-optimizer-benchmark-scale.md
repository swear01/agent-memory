---
title: 邏輯最佳化器的測資：ABC double 拒收 strash 圖、放大圖的 CEC 逾時、小圖計時擺動、HWMCC 變成 0 個 AND
scope: domains/eda
status: active
updated: 2026-12-28
tags: [AIG, ABC, benchmark, EPFL, IWLS, HWMCC, AIGER, double, GPU]
---

用於比較 GPU 邏輯最佳化器、ABC 與其他 GPU 工具。

## 小圖計時會擺動

1,000 AND 左右的圖，ABC 時間在同一台機器的不同輪次可差近一倍，是否達標會跟著翻轉。固定一份參考值，另外列出當期重測值。

## 用 ABC `double` 放大

ABC 的 `double` 只收 SOP logic。從 `strash` 直接接 `double` 會被拒絕，要先跑 `logic`，複製後再 `strash` 輸出 AIGER。

```sh
abc -q 'read input.aig; strash; logic; double; strash; print_stats; write_aiger doubled.aig'
```

兩次 `double` 可連著跑得到四倍圖。不要同時開很多個大型 `double`：11 個並行後，125 GB RAM 的主機曾失去回應（推定記憶體耗盡）。

放大也會改變工具內部依大小的分派，原尺寸不輸的 AND 數放大後可能變差。

### 和 CPU 比較

- 不要用固定比例推估 CPU 時間，實跑可能差一個數量級以上。
- GPU 版若加了演算法捷徑（例如提早停止），也移植到 CPU 版再比，才看得出硬體本身的加速。

### 放大圖的 CEC 逾時

整圖 `cec -n` 與 `cec -n -p` 都逾時時，可按副本分區驗證：

- 依原電路的 PI／PO 數，把輸入和輸出投影成相同的連續獨立副本。
- 先核對原圖的 SHA、PI／PO 總數，以及各分區完整覆蓋。
- 從每區的 PO 追 fanin，確認兩張圖都只引用該區的 PI。遇到跨區依賴就保留整圖驗證。
- 維持區內 PI／PO 順序，逐區跑 `cec -n`。判定方式見 [CEC 驗收腳本](abc-cec-large-aig.md)。

## 公開的大型 AIG

- [EPFL MtM](https://zenodo.org/record/2572934)：`sixteen`、`twenty`、`twentythree`，約 1,600 萬到 2,300 萬 AND，適合測顯存上限。
- [Berkeley 測資索引](https://people.eecs.berkeley.edu/~alanmi/benchmarks)：含 IWLS 2005。取得的四張真實設計規範化後約 65–89 萬 AND（netcard、leon 系列）。
- [HWMCC](https://fmv.jku.at/aiger)：工業模型，有很深的圖。含暫存器的要先切開成組合電路。讀進來變成 0 個輸出、0 個 AND，是因為性質寫在 AIGER 1.9 的 bad state 欄位，有些讀檔器會忽略且不報錯；先用 ABC（可經 BLIF）改寫成一般輸出，並確認 AND 數沒變。

## 排程

- 只用 CPU 的 ABC 不要拿 GPU 鎖。長時間的 ABC 固定在各自的核心上背景跑，報告註明是並行量的。
- GPU 鎖每量完一格就放。整批持鎖會讓別人的除錯排不進去。
- 看到某格退步，先用兩版交錯重測。一次重跑看到三格慢 17–67%，交錯後都沒有重現，推測是主機負載。

私人細節：用 `qmd.sh --private` 搜尋「logic optimizer benchmark scale」。
