---
title: "pono-llm 驗證結論與 gate 的限制"
scope: projects/pono-llm
status: active
created: 2026-09-16
updated: 2026-12-22
tags: [pono-llm, certificate, invariant, gate, evaluation]
---

# pono-llm 驗證結論與 gate 的限制

## 約束後的證明要回到原始模型檢查

- 症狀：候選 certificate 在原始 transition 的 C2 檢查被拒絕，或因 signal mapping 缺失無法完成。只靠加了 hint constraint 的 UNSAT 結果，不足以驗證這些 certificate。
- 對原始模型核對：Init 蘊含 Inv；Inv 與 Trans 蘊含下一步 Inv；Inv 蘊含安全性。
- 不要用同一個尚未證實的 hint 約束去驗證候選 invariant。
- 明確區分 certificate 被拒絕、mapping 未解決，以及原始模型是否安全。
- 候選 invariant 不歸納，不代表原電路不安全。另經證明有效的約束也不能一概判為不合法。（此界線未經驗證。）

## Gate 的 natural population 為零時記為 not-run，不是性能失敗

- 症狀：Gate 4B0 中，固定 corpus 經語言與 branch cap 篩選後，natural eligible population 為零。H5a 未執行。Development controls 的通過不等於 primary soundness 已跑。
- 保留原門檻與排除原因，不事後放寬，也不用 synthetic controls 補足自然族群。
- 空分母不能作為效能結論。In-process kernel 與含程序啟動的 solver 時間不能直接相除，稱為 speedup。
- 另有 leak-detection exclusion 與 Python bindings collection errors，不能宣稱所有 canonical gate 都已乾淨通過。
