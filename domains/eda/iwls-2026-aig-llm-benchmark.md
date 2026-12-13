---
title: IWLS 2026 AIG benchmark for direct LLM circuit synthesis
scope: domains/eda
status: active
updated: 2026-12-14
---

# IWLS 2026 AIG：評估 LLM 直接設計電路

IWLS Programming Contest 的 2026 任務給完整多輸出 truth table，提交須為等價 binary AIGER。若要衡量 LLM 的電路設計能力，固定輸入與預算，讓模型構造 AIG 或布林分解，保留模型產物，再用 ABC 驗等價並計 AND 數與邏輯層數。若另跑 ABC 最佳化，分別記錄處理前後的結果。用 2026 官方 virtual best solver（VBS）做歷史前緣對照。2027 沿用題目，但提交改為依官方 genlib 的 AOI/OAI 網路，使用不同的面積與時序成本。 [2026 題目、VBS 電路和結果](https://github.com/alanminko/iwls2026-ls-contest) · [2027 規則](https://www.iwls.org/iwls2027/contest/IWLS_2027_Programming_Contest.pdf)

- 快速驗證先選 `ex275`（公開最少 32 AND、7 層）或 `ex265`（37 AND、13 層）。這些是公開前緣上的解，最優性的證明另需精確合成。從 truth table 構造與從既有 AIG 改寫所需輸入不同，兩種實驗各自固定起點。可用 ABC 固定流程、高預算 `&deepsyn` 或 mockturtle 做對照，標明如何計入生成、搜尋和驗證時間。 [逐題 Pareto 表](https://github.com/alanminko/iwls2026-ls-contest/tree/main/results/pareto_tables)
- 2026 在每個 VBS 深度 (L) 取隊伍深度 ≤ (L) 的最小 AND 數，以 `floor(100 × VBS_AND / team_AND)` 計分，無合格解得 0。先平均同題 VBS 計分點，再平均 100 題。若要比較歷史改進，凍結公開 VBS 並記錄新增的非支配點。 [官方評分程式](https://github.com/alanminko/iwls2026-ls-contest/blob/main/score_iwls2026.py)
- Yosys `write_aiger` 產生的 binary AIG 可能在 ABC 讀回時合併同構 AND，造成 header 的 AND 數與官方成績不同。在 IWLS 2026 計分與選 seed 時以 `abc -q "read_aiger <aig>; print_stats"` 的 `and` 和 `lev` 為準；等價性仍用真值表的 `&cec -t`。以 Yosys 0.69+post 與 ABC 1.01 驗證過，這個差異足以改變同分 seed 的選擇。 [固定版本官方 scorer](https://github.com/alanminko/iwls2026-ls-contest/blob/91ad493f4b7732fcbf5384c24c18baef3e07a0c2/score_iwls2026.py)
- 查隊伍方法優先用參賽簡報、原始碼或 AIG 註解中的實際命令。前三名都在參賽流程用 ABC。冠軍用 LLM 輔助構造部分電路，再做 ABC Pareto 搜尋。台大 ALCom 的成品也記有 `rewire`、`r2rs`、`dc2` 等命令。其餘九隊的公開成品都可找到 ABC 寫檔標記。該標記只證明檔案曾由 ABC 產出或匯出。路徑中的方法名稱只是線索。同一成品可能跨隊重用，因此不能據此確認由哪隊執行，或推斷完整流程與 LLM 的個別增益。主辦方使用 ABC 驗收也需獨立看待。 [冠軍簡報](https://github.com/alanminko/iwls2026-ls-contest/blob/main/presentations/IWLS_2026_Contest_Presentation_Team_NUP.pdf) · [各隊公開 AIG](https://github.com/alanminko/iwls2026-ls-contest/tree/main/submissions)
- 補深度覆蓋時，淺段（低於語意結構 dmin）先用通用平面 SOP，不要先調結構旋鈕。乘法與平方器的壓縮樹、前綴加法器、Booth 等結構旋鈕合計只能移動 dmin 1–2 層。逐輸出 ISOP 加上依到達層平衡的 AND 與 Huffman OR 合併，在 7 題達到 VBS 最小深度，比 ABC `collapse; sop; fx` 淺 1 層。ring CA（ex295–299）的逐輪結構量到約 5 層/輪的下限：(p,v) 編碼、多輪塌縮、`&if -g -K 6..12`、`&sopb`、`&dsdb` 都無法突破，平面 collapse 面積是 VBS 中段的 1.5–7 倍。VBS 中段 AIG 的內部節點對不上任何輪狀態，所以下一步應找非逐輪分解，不要再調輪結構。用 `abc -q` 時不會載入 abc.rc，`resyn2`、`b`、`rw`、`rf`、`rs`、`rwz` 等 alias 會靜默失敗且不產生輸出，要寫完整命令名（`balance`、`rewrite -z`、`resub -K 8` 等）。

凍結公開 VBS 時以 `virtual_best_solver.tar.gz` 內電路的 ABC 座標為準。官方 commit 91ad493f 的壓縮檔有 2,186 個 Pareto 點，逐題文字表有 2,185 個，且 ex211、ex253 深度 15 的 AND 數各差 1。ex216 的深度 15 只在壓縮檔中。 [固定版本資料](https://github.com/alanminko/iwls2026-ls-contest/tree/91ad493f4b7732fcbf5384c24c18baef3e07a0c2)
- 使用者的 IWLS 比賽工作 session 開在 `~/iwls-contest`（repo `swear01/iwls-contest`，`main`），不是 `~/AIG`（GPU 優化器 repo）或 `aig-round6/iwls-*` 子資料夾；實驗檔仍用絕對路徑寫進 `aig-round6/iwls-ladder/` 等。使用者要平行時，用 HAPI `spawn_peer` 每題組開一個 session（DeepSeek 選 `agent: pi`、`permissionMode: yolo`；題組互不重疊、各自 NOTES 檔、每 session ≤3 process），不要在自己 session 裡開 in-process subagent。2026-12-14 的多族生成器分四組：FP8 ex240–249、dot/FMA 250–254、udiv 265–269、isqrt 275–279。
