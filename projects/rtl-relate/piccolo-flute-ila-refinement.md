---
title: Piccolo／Flute ILA refinement map 的 GPR 處理（NeuroAbs）
scope: project
project: rtl-relate
status: active
created: 2026-10-22
updated: 2026-12-22
tags: [neuroabs, piccolo, flute, ila, refinement-map, uf]
---

- **Piccolo／Flute 的 ILA 每個 GPR 都在 refinement map assertion 中，不能全部 havoc。** 按鎖存的 `__split_inst__` 拆成 mem、xk.frame (rd≠k)、xk.rs1=r 或 xk.write。word 級使用 keep／word／havoc，並以加法器的 Ackermann UF `uf0` 處理。
- **rs1 split、UF、property split 缺一會失去該次 Piccolo ADDI 的證明。** 先與簡單結構規則對照；該次簡單規則勝過 LLM 與 auto CEGAR。
- **Flute 的 `__IEND__` 可能晚於文獻 BMC 深度。** 先確認 property 實際觸發，再解讀 bounded pass。
- 相關實驗見 [NeuroAbs keep-or-X 實驗](neuroabs-decision-experiment-2026-10-22.md)。
