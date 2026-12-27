---
title: IWLS 2026/2027 合成競賽：計分、VBS 資料與 ABC 量測陷阱
scope: domains/eda
status: active
updated: 2026-12-28
---

# IWLS 2026/2027 合成競賽：計分、VBS 資料與 ABC 量測陷阱

題目給完整的多輸出 truth table，2026 提交等價的 binary AIGER。2027 沿用題目，但改依官方 genlib 提交 AOI/OAI 網路，面積與時序成本不同。[2026 題目、VBS 電路和結果](https://github.com/alanminko/iwls2026-ls-contest) · [2027 規則](https://www.iwls.org/iwls2027/contest/IWLS_2027_Programming_Contest.pdf)

- **計分：** 2026 在 virtual best solver（VBS）的每個深度 L，取隊伍深度 ≤ L 的最小 AND 數，以 `floor(100 × VBS_AND / team_AND)` 計分，沒有合格解得 0。先平均同題各 VBS 深度的分數，再平均 100 題。[官方評分程式](https://github.com/alanminko/iwls2026-ls-contest/blob/main/score_iwls2026.py)
- **AND 數對不上：** Yosys `write_aiger` 的 binary AIG 讀進 ABC 時可能合併同構 AND，header 的數字和官方成績不同，差異足以改變同分候選的選擇。以 `abc -q "read_aiger <aig>; print_stats"` 的 `and` 和 `lev` 為準，等價性另用真值表的 `&cec -t` 驗證（Yosys 0.69+post、ABC 1.01）。
- **凍結 VBS：** 以 `virtual_best_solver.tar.gz` 內電路的 ABC 座標為準。commit 91ad493f 的壓縮檔有 2,186 個 Pareto 點，逐題文字表只有 2,185 個；ex211、ex253 深度 15 的 AND 數各差 1，ex216 深度 15 的點只在壓縮檔中。[固定版本資料](https://github.com/alanminko/iwls2026-ls-contest/tree/91ad493f4b7732fcbf5384c24c18baef3e07a0c2)
- **查各隊方法：** 看參賽簡報、原始碼或 AIG 註解中的實際命令。[冠軍簡報](https://github.com/alanminko/iwls2026-ls-contest/blob/main/presentations/IWLS_2026_Contest_Presentation_Team_NUP.pdf) · [各隊公開 AIG](https://github.com/alanminko/iwls2026-ls-contest/tree/main/submissions)。同一成品可能跨隊重用，不能據此確定由哪隊執行或推斷完整流程。
- **2027 genlib 讀不進 ABC：** 官方 genlib 檔開頭有 BOM，ABC 會說庫裡沒有 gate。先去掉 BOM 再讀。
- **`&ttopt` 先試一題：** 某個 ABC 建置在 100 題真值表上沒有一題跑成，多數是 assert。排整批前先確認自己的版本能跑。
- `abc -q` 的 alias 陷阱見 [abc netlist and version pitfalls](abc-netlist-and-version-pitfalls.md)。

## 歷屆題庫大量重複，不能直接相加

逐檔解析 2022–2026 共 600 份真值表，並用 SHA-256 比對：

| 年度 | 題數 | 輸入位元 | 輸出位元 | 關係 |
|---|---:|---:|---:|---|
| 2022 | 100 | 5–16 | 1–77 | 原始題庫 |
| 2023 | 100 | 6–16 | 1–103 | 2022 的變形 |
| 2024 | 100 | 6–16 | 1–115 | 2022 的變形、重新編號 |
| 2025 | 200 | 5–16 | 1–77 | 100 題舊題、100 題新題 |
| 2026 | 100 | 8–16 | 4–32 | 15 題與 2025 相同 |

- 不重複的組合是 2026 的 100、2025 新題扣除重複的 85、2022 的 100，共 285 張。2023、2024 只適合測變形；它們的轉換關係來自官方簡報，不能只靠雜湊判斷。
- 2026 有不少題是同一函數的不同位寬。切訓練／測試要按函數家族切，不能按題切。
- 2026 有 64 題剛好 16 個輸入。限制題目大小要看總輸入位元；若限制「輸入加輸出 ≤ 25」會排掉 66 題。
