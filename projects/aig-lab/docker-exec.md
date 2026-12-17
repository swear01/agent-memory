---
title: AIG Lab Docker exec 與未結束的工具呼叫
scope: projects/aig-lab
status: active
updated: 2026-12-18
---

# AIG Lab Docker exec 與未結束的工具呼叫

分析內圈過早停止、逾時或重複失敗時，先對照工具開始事件與結束事件。被截止機制終止的最後一次執行可能有 solver.py 和啟動標記，卻沒有 result.json。只統計完成事件會漏掉耗時最長的動作。用啟動時間、截止時間及最後完成的模型與工具事件區分工具執行和模型等待。

Python 包裝程式可能正常退出，卻將下層 ABC 或 Yosys 的資源錯誤轉印到 stdout。檢查文字輸出和 stderr、Docker exec 是否啟動解題程序，以及起訖 cgroup 的 pids.events、memory.events 和實際 cpuset。OCI 在啟動前失敗時，候選檔或工作區快照可能只存到診斷文字。保留原始紀錄，排除基礎設施錯誤再解讀解題品質。證據見 [開發批次暫停紀錄](https://github.com/swear01/aig-lab/issues/5#issuecomment-7815681307) 與 [試跑檢查](https://github.com/swear01/aig-lab/pull/7)。
