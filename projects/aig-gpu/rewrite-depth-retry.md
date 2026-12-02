---
title: AIG rewrite 深度重試要計入較大 ID 的重用節點
scope: projects/aig-gpu
status: active
updated: 2026-12-03
tags: [AIG, rewrite, depth, EPFL]
---

放寬 `rewrite --max-depth` 後若 AND 反而大增，先分別數深度重試、整批回退和丟棄的勝出者。正向 ID 掃描更新了較小 ID 的依賴，較大 ID 的重用仍拿到快照層數。EPFL div 在 D=4400 的舊提交重試估計 4373、重建後卻是 4405，接著整批回退砍掉三分之二的勝出者。CPU 修復使用重建時序找延遲來源，並以逆拓撲所需層數作保守的替代清單，連原 fanin 也保留預算，因為成環可以還原舊根。裝置端可用其他方法，最後以重建圖的 PO 深度、CEC、無環與 canon 冪等驗證。[AIG PR #41](https://github.com/swear01/AIG/pull/41)

比較不同上限時保留各輪深度與勝出者數。div 無上限收斂時深度為 4422，中途達 4447，因此以 4422 當每輪上限會走不同路徑。voter 的舊版單輪 `-z` 放寬後多 9 個 AND，兩組都未觸發提交重試。這類情況應追候選選擇與重建化簡。#41 在 CPU 的 `-z` 同增益時先選 own 與 prot 較小的候選，六張測圖的三個上限才都達到不增加 AND。

GPU 改成平行查重後，放寬上限仍可走到不同的 `-z` 收斂點。先確認每輪實際 PO 深度、整批回退計數與 positional CEC，再同鎖複測各上限。#43 的 div 在較寬上限有更低 AND 的結果，同時也重現 4,400 放寬至 4,422 後的 AND 上升。獨立多輪搜尋的 AND 單調性須實測，不能從深度上限驗證或修復成功推論。 [AIG PR #43](https://github.com/swear01/AIG/pull/43)

看到窄深圖單輪 AND 明顯高於 CPU 時，先固定輸入與勝出集合，交叉比較 cut 來源、CPU greedy 與 GPU claim/win，以及已驗證的深度修復結果。EPFL sqrt 的 GPU 初次重建是 19,205 AND／5,492 層。深度上限為 5,058 時，先剪除超限路徑使結果變為 24,229 AND，改先用逆拓撲預算則為 19,642 AND。固定修復策略後，改用 CPU greedy 沒有改變 AND，H5 種子 cuts 還多 45 個 AND。這種差距應先追修復丟棄數，而不是增加 cut 預算。保留整批深度重驗和 fallback，再測同深度的大圖，確認門檻未把其他路徑拖慢。 [AIG PR #47](https://github.com/swear01/AIG/pull/47)
