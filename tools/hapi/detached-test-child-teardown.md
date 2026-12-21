---
title: "測試隔離也必須回收 detached child"
scope: tools/hapi
status: active
updated: 2026-12-22
---

# 測試隔離也必須回收 detached child

一般 suite 重新納入啟動真實 detached session 的 integration test 時，若只隔離 Hub 與 home 的暫存目錄，卻沒有統一回收 test child，刪除 home 後會留下 orphan。

生產 session 保活與測試 teardown 是不同責任。保存 test-owned PID 或 process group、分開追蹤 worker state、限制繼承的環境，並確認程序已退出後才刪除暫存目錄。

## Runner 由自己的 shutdown 路徑回收

Session 或 terminal child registry 不宜殺 runner 本身。若 stage-2 tree-kill 先殺 runner，會跳過 `stopRunner` 的 graceful cleanup，下一個測試會讀到 stale PID。分開追蹤兩種程序的所有權，重用狀態時核對 PID 身分與實際可用性。

若採 `pkill` 或字串比對，先排除清理 shell 自己，避免命令提前退出又留下程序。應逐項按本次擁有的身分回收，並驗證程序已退出。
