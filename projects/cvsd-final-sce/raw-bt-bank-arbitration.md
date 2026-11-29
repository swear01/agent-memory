---
title: CVSD RAW traceback row replay bank arbitration
scope: projects/cvsd-final-sce
status: active
updated: 2026-11-29
tags: [sce, raw, traceback, phase12, sram]
---

在 24-bank RAW 的 K16 菱形逐列回放中，以 `(bank, word)` 核對同列讀取。模型若把需求直接做成 bank set，左右 circular halo 可能和普通像素在同一 bank 而位於不同 word，會漏算一筆。先做已提交 seam 的 inverse rank，再仲裁。最多 19 個非 wrap 邏輯位置，加上四刀 WB epoch 內最多三個 pending cut，普通窗最多跨 22 個實體欄位，仍可一拍發讀。僅 wrap halo 有同 bank 別址時，留一拍發該 byte。Q 檢查比對完整 `{row,word}`，另用 scalar miter 比對所有實際 taps、cost 和 seam。

估逐列旋轉收益時，基線用實際 phase12 `(x+12*(row&1)) mod 24`，以已套 inverse rank 的位址重排並計入 compact63 query 與尾洞。原本用 `x mod 24` 的差額可能高估收益。SCE282 的兩 context 校準模型中，rot7 僅省約 2%，且介面會牽動 ingress、前掃逆旋轉、WB 與每列 MAP 尾洞。改配置前先用真正 bank map 做 A/B。 [SCE282 RTL 與觀測器](https://github.com/swear01/cvsd-final-sce/commit/25170b13d4aa980fc5035e25d5d8fabe5f8fa402)
