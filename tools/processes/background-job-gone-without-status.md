---
title: 背景工作消失，log 空白也沒有 status 檔：先查是不是別的 agent 停掉的
scope: tools/processes
status: active
updated: 2026-12-28
tags: [kill, process-group, SIGTERM, wrapper, agent, transcript, log]
---

# 背景工作消失，log 空白也沒有 status 檔

**症狀：** 長時間工作的程序不見了，log 是空的，wrapper 也沒有寫出 exit status。看起來像 OOM、重開機或工具當掉。

**查到的原因：** 同一個 repo 的另一個 agent 被要求「更新文件並 commit」。它發現背景工作還在改資料檔，就自己送 `kill -INT <pid>`，再送 `kill -TERM -<pgid>`。wrapper 和主程式一起死，所以沒有 status；主程式只在正常結束時輸出，所以 log 空白。

**怎麼查：**

1. 先讀 log 結尾。殘留的「執行中」標記檔不能證明工作還在，也不能證明被殺；有一次同樣的外觀其實是主程式以錯誤碼結束，報告就在 log 最後。
2. 用 `uptime` 和 cgroup 的 `memory.events` 排除重開機與 OOM。沒權限讀 kernel log 就標成「未檢查」；單一 cgroup 沒有 OOM 計數，不能排除全機的 OOM。systemd 的 `result=resources` 也不等於主機資源耗盡。
3. 在本機各 agent 當天的對話紀錄中搜尋那個 PID、PGID 和 `kill`，時間對上就是直接證據。

**預防：**

- 啟動長工作時，在 repo 留標記檔，寫明 PID、負責的 session 和「不要停止」。
