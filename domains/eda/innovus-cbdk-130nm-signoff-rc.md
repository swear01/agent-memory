---
title: "CBDK 130 nm 套件的 Innovus RC 抽取錯誤與 signoff 模型"
scope: domains/eda
status: active
created: 2026-12-22
updated: 2026-12-22
tool: innovus
tags: [innovus, quantus, RC, CBDK, 130nm, signoff]
---

Innovus 25.10-p002_1 對 CBDK 130 nm 套件的 `icecaps_8lm.tch` 有以下狀況：

- IQuantus high 回報 `EXTIQUANTUS-291`：只有舊 ICECAPS 模型，且缺必要的 RCgen 模型。
- Standalone Quantus signoff 的內層回報 `EXTGRMP-341`，表示 LEF 到技術層的映射缺失。外層可能只顯示 `IMPEXT-5016` 與 `No such file or directory`。
- 先讀內層 extractor log，判斷是模型、映射還是執行檔的問題。

要驗 signoff 時：

1. 取得對應製程的 RCgen techfile 與 CCL layer map。
2. 從小型 routed DB 實跑 signoff `extractRC`。
3. 確認成功抽取後才採計 STA。

同一套件在 gups 的舊 routed SCE295 DB 上實跑 TQuantus medium，回 `NREX-87`／`NRIF-19`。同一套件的同檔曾以 Native Detailed low 成功（SCE226）。使用 TA 套件做 APR 時，保留 medium 的錯誤碼，改用 native low 繼續產出，並在結果中標註實際抽取引擎與 effort。原 cap-table 的 low-effort 結果適合流程診斷。見 CVSD SCE295 finish 的 signoff／high 探針。

相關：[[innovus-postroute-eco-closing]]
