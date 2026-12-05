---
title: 追查 SCE 閘級模擬中延遲出現的 reset X
scope: projects/cvsd-final-sce
status: verified
updated: 2026-12-05
---

RTL 回歸通過、閘級模擬收到輸入卻沒有輸出時，用相同 testbench 和 cell models 分別跑 DC mapped 與 FIT 網表。做零延遲診斷時啟用 `+notimingcheck +nospecify`，限制 log 大小，並記錄模擬時間、時脈邊緣數、輸入與輸出計數。兩版在相同拍數出現第一個控制 X，即可從 DC 網表開始追。用同一 pattern 的已知正常網表對照，從第一個控制 X 逆推到產生它的比較器，再回看比較運算元從 reset 起的 D、Q 與時脈。

SCE388 B 的計數器最高位 `tN[4]` 在有效同步 reset 後仍為 X。直到第 7,113 拍，低四位首次在相關控制條件下等於 4，高位才決定五位元相等比較的結果。第 7,114 拍 `slot_end` 變 X，下一拍 FSM 變 X。DC 將計數器正反相回饋合併到 reset 的組合邏輯，已知 0、1 代入都能清零，四態模擬仍可能保留 X。

驗證根因時，在診斷用模擬只對該位元的 D 做一次介入，讓它跨過一個有效 reset 上升緣取 0，隨即釋放。以原網表作未介入對照，比對後續狀態、逐字輸出和完成拍數。此案在 PAT2 與 PAT5 均恢復全部預期輸出與基準拍數，原網表兩案均跑到 watchdog 且輸出為零。正式驗證沿用未強制訊號的網表與測試。[SCE388 實驗 ledger](https://github.com/swear01/cvsd-final-sce/blob/main-codex/exp/goal/LEDGER.md)
