---
title: AIG Lab Docker exec 與未結束的工具呼叫
scope: projects/aig-lab
status: active
updated: 2026-12-18
---

# AIG Lab Docker exec 與未結束的工具呼叫

分析內圈過早停止、逾時或重複失敗時，先對照工具開始事件與結束事件。被截止機制終止的最後一次執行可能有 solver.py 和啟動標記，卻沒有 result.json。只統計完成事件會漏掉耗時最長的動作。用啟動時間、截止時間及最後完成的模型與工具事件區分工具執行和模型等待。

Python 包裝程式可能正常退出，卻將下層 ABC 或 Yosys 的資源錯誤轉印到 stdout。檢查文字輸出和 stderr、Docker exec 是否啟動解題程序，以及起訖 cgroup 的 pids.events、memory.events 和實際 cpuset。OCI 在啟動前失敗時，候選檔或工作區快照可能只存到診斷文字。保留原始紀錄，排除基礎設施錯誤再解讀解題品質。證據見 [開發批次暫停紀錄](https://github.com/swear01/aig-lab/issues/5#issuecomment-7815681307) 與 [試跑檢查](https://github.com/swear01/aig-lab/pull/7)。

若工具長時間佔用一核，最後一筆是 Python 3.12 從 `/` 執行遞迴 `glob.glob`，先檢查目錄符號連結。隔離容器中已用裝置號與 inode 驗證兩個可重訪相同目錄的路徑，包含 sysfs 的 firmware_node／physical_node 往返，以及 procfs 的程序 root 連回容器根目錄。只略過其中一個仍可能反覆列舉另一個。診斷時用短時限逐一比較原查詢、略過兩個虛擬檔案系統、不進入目錄連結、只列舉工作目錄，並保留證據。glob.glob 完成後才對結果切片，無法限制遍歷量。未保存呼叫執行時堆疊時，區分可重現的機制與歷史程序最後所在位置。
