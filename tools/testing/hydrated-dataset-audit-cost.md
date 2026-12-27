---
title: "有 DVC 資料的工作區跑 pytest 很慢：重型稽核要用環境變數開關，光靠 marker 不夠"
scope: tools/testing
status: active
updated: 2026-12-28
tags: [pytest, xdist, dvc, audit, ci]
---

# 有 DVC 資料的工作區跑 pytest 很慢

**症狀：** 有 DVC 資料的工作區跑完整測試要 346 秒，其中單一 registry 測試逐檔 hash 就占 280 秒。

- 把完整資料稽核移出預設 pytest、刪掉重複的端到端測試，再加 `pytest-xdist`，降到約 10–13 秒。
- worker 數要實測：32 核共用主機上 4／8／16 個平均 15.8／12.7／13.6 秒。量時間或記憶體的測試固定 `-n 0`。
- **自動選測試的腳本又把重型稽核帶回來。** commit 前檢查依 staged diff 觸發完整稽核，每次 staged 內容一變就重新 checkout 約 43 GB。改成必須設定環境變數才執行，hook、CI 和 agent 都不會自動跑。

結論：重型稽核要有明確開關，光靠 marker 或文件提醒不夠。代價是正式入庫（promotion）時必須有人明確下令跑完整稽核，包含 hash、tamper、symlink 與路徑界線。
