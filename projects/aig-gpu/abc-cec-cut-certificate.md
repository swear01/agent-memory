---
title: 大型 AIG 單次 ABC CEC 逾時時用逐替換證明
scope: projects/aig-gpu
status: active
updated: 2026-12-06
tags: [AIG, ABC, CEC, resub, verification]
---

大型 AIG 的 `abc -q 'cec -n INPUT OUTPUT'` 可能卡在 FRAIG 或 SAT，EPFL hyp 和 hyp×2 即使分 PO 或驗證連續的替換前綴也曾逾時。若每個替換對切窗的全部輸入列都等價，可先逐替換做位置 CEC，再獨立重建全圖。只從原圖與同批已提交替換取資料，並把證明綁到實際輸出的 SHA-256。


netcard 的 resyn2 驗收若卡在未分區 CEC，可直接跑 `abc -q "cec -n -p INPUT OUTPUT"` 對原始輸入與量測輸出做分區 CEC。PR #81 的未分區比較超過 20 分鐘仍在跑，分區版完成 2923 個分區並回報等價。保留 `-n` 以固定 PI／PO 順序，結論要核對最後的 `Networks are equivalent`。對分區比較也逾時的電路再使用下面的逐替換證明。 [AIG PR #81](https://github.com/swear01/AIG/pull/81)

1. 用原始 AIGER 和規範化後的快照做 `cec -n`，固定 PI／PO 順序，保存兩個雜湊。
2. 取得真正提交的替換集合，扣除因衝突、成環或深度被丟棄的根。對每個根從快照 fanin 重建原函數，再從替換描述建新函數。兩者使用同一組獨立的 cut PI。某個引用走出 cut 而找不到對應 PI 時，該證明失敗。把多個無共享 PI 的切窗放進一對 AIGER，一次位置 CEC 可證一批。
3. 另用無環的 alias DAG 展開同一批已證替換，照原順序接回全部 PO。用 `cec -n` 比對這個獨立產生的全圖與量測輸出。CPU 和 GPU 若選到不同替換，可用已完成上述證明的 CPU 輸出作為另一份全圖 CEC 的對照。
4. 保存原圖、快照、各組切窗、獨立重建圖和最終輸出的雜湊與正向 CEC 日誌。ABC 分割模式的進度有時以 CR 分隔，可先把 CR 轉成換行，再檢查有整行以 `Networks are equivalent` 開頭。逾時或未判定的比較不能當證明。

在 AIG 的 B2 resub 驗收用這個方法證明 hyp／hyp×2 的 CPU 輸出，分別覆蓋 5,915／11,830 個提交替換。GPU 的輸出再對已證 CPU 錨點做 CEC，ABC 以結構雜湊直接通過。 [AIG CPU resub PR #51](https://github.com/swear01/AIG/pull/51)
