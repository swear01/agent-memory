---
title: 低錯誤率網格模擬太慢：寫 GPU 版前，先用稀疏抽樣略過全零線
scope: domains/coding-theory
status: active
updated: 2026-12-28
tags: [Monte Carlo, rare events, error-correcting codes, simulation]
---

- 在買更多運算時間或寫 GPU 版前，先找可跳過的工作。當第一輪各條線的輸入獨立且輸出大多全零，可用精確分布抽取整條線的輸出遮罩，幾何跳距略過全零線，再跑後續解碼。
- 保留線內的關聯，不能把輸出改抽成獨立 bits。用小案例對照原本逐格解碼，也核對抽樣機率。
- 有精確遞迴可算時，拿它檢查以網格為單位的信賴區間是否包含精確值；低階近似可能和模擬差到一兩成，不能當成驗證基準。

私人細節：用 qmd.sh --private 搜尋「rare event 網格 模擬 案例」
