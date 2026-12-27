---
title: "合成後 netlist ECO 降能量：腳位對調、早到訊號與 clock gate"
scope: domains/eda
status: active
updated: 2026-12-28
tags: [design-compiler, ECO, glitch, pin-swap, clock-gating, PrimeTime, z3]
---

# 合成後 netlist ECO 降能量

適用：指標含「能量 × 面積」，RTL 已定。小改 RTL 會讓 DC 重新 mapping 不相干的區塊，能量漂約 0.5%，小改進被蓋掉；netlist ECO 只動指定的 gate。一個 0.13 µm、約 6.7 萬 µm² 的設計，光靠這類 ECO 讓分數降約 14%。`set_ungroup false` 只保留階層邊界，擋不住重新 mapping。

放的位置：`compile_ultra` 與 `optimize_netlist -area` 之後、`change_names` 之前，由合成腳本自動執行。先定 period 再做：清單靠 cell 名稱，重新合成後會全部失效（那次分數差約 7%）。

## 有效

1. **clock gate 切細、換型或刪多餘的（約 4 成收益）。** flop 的 CK pin 能量遠大於 D pin。counter 高位只在進位時給 clock；證明 enable 已被上層蘊含的 gate 直接刪。換型見 [or style clock gating](or-style-clock-gating.md)。
2. **晚到的 select／enable 換成早到的等價訊號（約 3 成）。** 找一個直接從 flop 出來、在「結果會被採用」的每一拍都相等的訊號，把 load 改接過去。
3. **可交換腳位對調（約 2 成），面積不變。** 同一顆 cell 各輸入腳的內部能量不同，全加器的 carry-in 常明顯較低，DC 分配腳位時不看這件事。把最晚到、最常翻的 net 接到便宜的腳。
   - 用 `.lib` 的逐腳內部能量加輸入電容當成本、閘級模擬的實際翻轉數當權重，逐 cell 選順序；全加器的候選要重跑整個模擬。
   - 做過一輪全加器後，再換約 1,100 個 cell 又降約 1.2%。只用「翻轉率×到達時間」的通用規則，模擬中只拿回約三分之一。
   - 時脈網路上的 cell 不碰。
4. **其餘（約 1 成）。** flop 後的 inverter 改用 QN；用跨 cycle 的數值範圍簡化邏輯（三個進位最多一個為 1 時，XOR3 可換 OR3）。

## 反效果或收益太小

- 把高活動錐裡的 cell 全縮到最小：變慢、glitch 變多。排除這個錐，再逐顆縮並查 setup。
- 在高活動 net 上放大 cell，或用 delay cell 對齊 bus。
- 局部重新映射：掃過 2–4 個 cell 的叢集，全設計只有 10 處能合成單一 cell（模擬估計）。
- 剩餘能量集中在 flop 的 CK 與 D 腳時，netlist ECO 幫助有限，回頭做 RTL 或 clock gating。

## 驗證與估算

- 多半只在「會被採用的 cycle」等價。z3 證明要附拿掉前提的反例對照，必須得到 SAT。前提過期的問題見 [eco proof vacuity and scope](eco-proof-vacuity-and-scope.md)。
- 二值證明看不到 X。新的 clock enable 要在該功能模式以外強制放行，否則 gate sim 會卡在 X。
- 每個 ECO 寫成「檢查 ref 與接線 → 修改 → slack 變差就復原」，不符時印 `NOT APPLIED`；DC 有時靜默回傳 0，要讀回接線。檢查的漏洞見 [dc post compile netlist eco](dc-post-compile-netlist-eco.md)。
- 先做能騰出 slack 的 ECO，原本因 setup 被拒的之後可能裝得下。
- 自製模型的排序比幅度可信：一次腳位對調實測只有預測的 0.45 倍，消 glitch 則是 1.5–3 倍。
- 用自製重播模型估 ECO 的能量時，把修正量縮成 75% 和 50% 再算一次。正負號在各比例下都不變的，才拿去跑正式流程。
- 先確認功耗工具連到哪個 corner。曾用 slow library 推估漏電占 20%，PrimeTime 實際連 typical，只占約 4%。拿閒置 cell 的功耗和各 `.lib` 的 leakage 對照。

私人細節：用 `qmd.sh --private` 搜尋「post synthesis netlist eco energy」。
