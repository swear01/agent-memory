---
title: VGuide 多次提案與失敗 round 必須按實際請求計算預算
scope: projects/cpachecker
status: active
updated: 2026-12-22
---

# 多次提案與失敗 round 的預算計算

以下四項是已修正的 production 行為。改相關程式時要保留，否則 one-shot 與逐輪比較會被污染：

- 第一輪 SAFE 原本強制只抽一次，忽略明確設定的 `llmSamplesPerCall=K`。現在首輪與後續輪都尊重 K；預設 K=1 不變。
- Ensemble 原本把所有回答合併後套用單份 response 上限，第一份回答填滿時後面的回答會被完全丟棄。現在每份先按 head/formula 去重並限額，再跨回答穩定合併；重複候選不吃同一份回答的 unique-item 額度。
- `vguide.enableValidationFeedbackRepair` 預設 true。等預算實驗可在兩臂都設 false，避免 repair 額外消耗請求。這不是通用全域預算框架。
- scheduled/source-prior 的 primary IOException 仍扣 round 與 wall 額度。否則每個後續 refinement 都可能把失敗視為未使用額度，繼續呼叫。

Round 不等於 HTTP 次數：每輪 K 次 primary draws、retry 與 conditional repair 必須分開記錄。固定比較為 first_spurious K=4 與 every_n K=1/max4 rounds，兩臂 retries=0、repair=false；失敗與未觸發都保留，不補抽。

改這些類別後，Options/Ensemble/RepairFlow/Scheduler 的 focused tests 要跑，並應包含「六次 refinement 連續失敗只允許四次 request」的 bridge 測試。clean build 保留 Error Prone 與 -Werror，只有已知的 IdentityHashMapUsage 可作窄域例外；checkstyle 要過。

固定 development panel 的 live verifier/provider 結果仍要另行驗證。不能以 focused tests 或 executable packet 代替收益。

報告：`<experiments-root>/reports/issue269-fixed-panel-20260921/`。
