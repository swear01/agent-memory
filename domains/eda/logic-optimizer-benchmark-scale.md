---
title: 邏輯最佳化器的測資與 ABC 對照：fraig 的新版指令、ABC double 拒收 strash 圖、放大圖的 CEC 逾時、小圖計時擺動、HWMCC 變成 0 個 AND
scope: domains/eda
status: active
updated: 2026-12-29
tags: [AIG, ABC, fraig, benchmark, EPFL, IWLS, HWMCC, AIGER, double, GPU]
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
- **同名的舊指令不是 ABC 最快的作法。** `fraig` 之外還有 `&fraig -x`、`&fraig -y`（預設關閉），單執行緒在百萬級 AND 的圖上比 `fraig` 快數十倍；只跟 `fraig` 比會灌水。寫加速比前先看 `&` 開頭指令的 `-h`，並寫明對手的完整指令。
- **輸了先比工作量，不只比秒數。** 數兩邊的 SAT 呼叫次數、pass 數。`fraig` 類的指令若多出百倍 SAT 呼叫，原因通常是反例沒有持續回饋模擬，或缺少針對候選對產生的輸入，不是硬體慢。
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

## 隨機搜尋器的 A/B 篩選

- **先量快篩的誤判率。** 把對照組自己的種子拆成兩半互比，數有幾成會「通過」。種子只有兩三個時可能到四分之一，這種快篩只能淘汰明顯變差的。
- 快篩勝出的要換新種子、用較長的時間再驗一次，只看一次，不和快篩的數字合併；直接相信快篩的差距會高估。
- **單獨測一個新步驟的增益，要從已收斂的結果出發。** 從粗糙的起點量會高估，放進整套流程後常只剩一小部分。
- 要證明「拿掉某個工具沒有變差」，開跑前先定好可接受的差距，用信賴區間的上端判定。「差異不顯著」不等於沒有變差。

私人細節：用 `qmd.sh --private` 搜尋「logic optimizer benchmark scale」。
