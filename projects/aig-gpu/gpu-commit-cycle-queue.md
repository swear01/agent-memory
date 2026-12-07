---
title: AIG GPU 提交先找成環依賴，再平行建圖
scope: projects/aig-gpu
status: active
updated: 2026-12-07
tags: [AIG, CUDA, commit, profiling]
---

`finish_unresolved` 很慢時，先看 `prepare_ready` 和 `finish_ready` 的 trace。若佇列 kernel 幾乎立即結束，待解節點可能全被循環卡住。AIG 的 sixteen 與 Netcard `resub` 單擴 ready queue 就出現此症狀。這時先在分組 DFS 還原成環的替換根，再重建等待邊和佇列，把 AND 建立與結構雜湊交給已就緒的 workers。對極寬圖，搜尋只需從尚未解決的前向替換引用開始。原始 fanin 依舊編號嚴格向後，每個循環必有一條非遞減的替換依賴。分組仍需納入可能還原的原 fanin。

前向入口可能改變丟根順序和下游 pass 的 AND。Ridecore 上量到同深度的整鏈 AND 上升，所以採前向入口前要量整鏈與單算子。保留較窄圖的全入口也可把拆環和並行建圖分開。用含前向 alias、成環與成環後 fork/join 的固定勝出集合檢查丟根數、等價性和 `canon` 冪等，再以同 GPU 的暖跑與 kernel trace 驗證。

[AIG PR #62](https://github.com/swear01/AIG/pull/62)

在 `5d3e40c` 量 twenty 的暖跑第一個 rewrite，先計數再選演算法。約 1,140 萬個未解析節點只有約 16 萬個被 DFS 走訪，約 7 萬個前向起點集中在同一元件。約 4.4 萬次 rollback 全是兩個零新 AND 的 winner 互相 alias，回溯距離為零。遇到這種 trace，記 cycle 長度、回溯距離與每元件的 seed 數，才能判斷增大 ready queue 是否碰得到瓶頸。按 gain 提前平行拆對的兩個 tie-break 原型在 twenty 整鏈加快 14–16%，AND 多約 2,500–3,800 個。修改選根次序須對照整鏈 AND 與深度。保留 DFS 次序時，可用既有緩衝區直接存唯一的未解析 child；走到互指對的第一個端點，依原 DFS 規則還原第二個。
