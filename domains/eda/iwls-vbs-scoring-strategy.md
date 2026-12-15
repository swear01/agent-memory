---
title: IWLS 2026/2027 VBS 逐深度計分的策略推論（哪些點會計分、多交點會不會害到自己）
scope: domains/eda
status: active
updated: 2026-12-15
tags: [IWLS, VBS, Pareto, scoring]
---

# IWLS VBS 逐深度計分：決定該交哪些點

規劃 IWLS 2026/2027 要交哪些 (delay, area) 點、或判斷「多交深的解能不能補淺層劣勢」時，照下面的規則推論，不要以為深度區間內的每一層都會計分。官方規則和 scorer（`score_iwls2026.py`，commit 91ad493f）**沒有規定每題的深度範圍**；只有檔名 `exNNN_LLL.aig` 隱含 level ≤ 999。2027 沿用同一套逐深度計分，只把 delay 換成 genlib 上的 static timing。 [官方 repo](https://github.com/alanminko/iwls2026-ls-contest) · 計分公式另見 [[iwls-2026-aig-llm-benchmark]]

- **只有 VBS 的 level 會計分，區間中間的 level 不算**。所有隊伍的點聯集後做 Pareto 篩選，留下來的點的 level 構成 L 集合；每題分數是這些 L 的算術平均，各 L 權重相同，沒有依深度加權或衰減。
- **單一 L 內的懲罰是反比，不是對數**：`floor(100·VBS/own)`。1.1× → 90、2× → 50、10× → 10；沒有 level ≤ L 的點 → 0。越接近 VBS，每省一個 AND 越值錢；很爛的點仍勝過沒有點。
- **只做得更深但 area 沒有更小的點完全沒有作用**。例：別隊有 (100, 500)，我們交 (200, 1000) 會被支配，不會新增 L=200，101–199 也不會因此計分。點要進 VBS，必須讓 area 小於所有隊伍在 level ≤ l 的最小 area。
- **能新增 L 的兩種方式**：(a) 比 VBS 最深的點更深，而且 area 小於全場的最小 area（很難）；(b) 填 VBS 中間的空洞：l 介於 L_a < l < L_b 時，只要 area < VBS_area(L_a) 就行（容易得多）。新增的 L 我們拿 100，平均就上升，可以稀釋淺層的 0 分。例：17 個 L、5 個 0、12 個平均 80 → 56.5；再填 10 個空洞且都拿 100 → 72.6。
- **2026 frozen VBS 的空洞很多**：每題 VBS 的 level 數中位數 17、平均 21.9；[L_min, L_max] 內 60.6% 的 level 是空的（由 `data/vbs_fronts.tsv` 算出）。有些題已經排滿，例如 ex200 從 13 到 70 每層只差 1～幾個 AND；有些題跳很大，例如 ex202 從 15 直接到 32。REPORT Q2 的 caps 只設在既有的 VBS 深度，沒有專門瞄準空洞。這還是一個未驗證的方向，要先估算收益再投入。
- **多交 Pareto 點基本上不會害到自己**：被別隊支配的點直接被忽略；進了 VBS 的點在那個 L 就拿 100。唯一的例外是我們的新點同時支配了好幾個 VBS 點：L 變少了，淺層的 0 分被稀釋得比較少，平均可能下降（例：0/90/90 → 0/100）。交之前用 `joined_score.py` 試算。
- **真正會扣分的是別隊去填空洞**。那些新增的 L 上，我們只能用 level ≤ l 的點去比，跟我們有沒有交點無關。2026 模擬是樂觀的，因為 frozen VBS 不會再改進；2027 的強隊也會填空洞，我們填的 L 有一部分會被取代，到時就不是 100 分，而是看和他們的差距。

比較 IWLS ladder 兩輪結果時，先固定 `virtual_best_solver.tar.gz` 的 2,186 個深度。2026-12-15 的外部工作目錄 `scripts/common.py` 中，`extended_fronts` 會納入所有登記點超過 VBS 最深處的相異深度，連被支配的點也計入分母。因此同一批資料讀完整登記表和只讀 `FRONTS.tsv` 會有不同的延伸分數。驗證方式是比較兩份輸入的固定 VBS 逐深度分數，應完全相同。估計實際參賽成績則把候選與凍結 VBS 聯集，重新取 Pareto 後再計分。逐深度封頂 100 是內部比較指標。[實測對照](https://github.com/swear01/iwls-contest/issues/2)
