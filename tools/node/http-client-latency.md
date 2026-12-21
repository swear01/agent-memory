---
title: Node.js 本機 HTTP 延遲要拆出 idle socket 排程與 CLI 首回應耗時
scope: tools/node
tool: nodejs
status: active
updated: 2026-12-22
---

# 先定位送出 request 前的等待

症狀：在 Windows、Node.js 24.19.0（內建 Undici 7.29.0）上，同一本機 health endpoint 用 fetch 約 15 ms，`node:http` keep-alive 不到 1 ms，且零錯誤。不能只看端到端時間就歸因於 server、網路、TCP handshake 或遊戲 IPC。

診斷：用 fork 出的獨立 server 重現，並追蹤 `undici:request:create`、`undici:client:sendHeaders` 與 idle-validation timer。這次追蹤顯示 fetch 每次都經過 `scheduleIdleSocketValidation`，timer 等待時間與 request create 到 send headers 的時間相符；送到 server 與 server 處理的時間都很短。fetch 全程重用同一個 local port，沒有新連線。

`scheduleIdleSocketValidation` 用 `setTimeout(callback, 0)`；validation pending 時 `resumeH1` 暫停重用 idle socket，callback 才恢復派送，與 trace 的等待位置相符。這不證明 Windows kernel timer 是成因。

- 核對 Node 實際打包的 source，不要只依 `process.versions.undici` 找同名 upstream tag；兩者可能有不同補丁。
- 不是所有 fetch／Node／Windows 都固定慢約 16 ms；另一程序曾量到約 1 ms。
- 改 header（預設 fetch、明確 Connection keep-alive、帶 AbortSignal）後仍約 15 ms，header 變更不是可靠修復。
- 保留版本與呼叫條件，升級後重新量測。

# 專用低延遲 client

對已確認路由的小型 agent API，可用標準庫 `node:http`／`node:https` 加上明確擁有的 keep-alive Agent，避開上述 client 路徑。

- 整個 agent run 重用同一 client；退出時關閉 pool 與尚未完成的 requests。不改全域 timer，也不 patch Undici 內部。
- 一次性 CLI 的完整耗時約 100～127 ms，包含程序初始化、設定、HTTP 與輸出，不能全部算成程序啟動。以單一長駐 Node 程序讀 NDJSON 命令，可避免每筆指令重做初始化並重用 HTTP pool。
- 對外部工具或 agent 的整合範例，把 SDK/client 建在迴圈外。

替換 transport 時要保留：

- 精確的路由、method 與認證限制。
- 回應大小上限。
- 涵蓋 socket queue 與 response body 的完整 wall-clock deadline。Socket inactivity timeout 不能單獨代表完整 deadline。
- 退出清理。
- 會改狀態的操作不要自動 retry：timeout 或斷線後，server 可能已完成操作，先查狀態再決定後續動作。

測試至少包含：同一 endpoint 的交錯 A/B、warm-up 與連線重用、socket queue 與 body 延遲、半截回應、超大回應、close 取消、mutation 不重送。端到端含 IPC 或遊戲負載時，不能當成可重播的確定性情境；要隔離 client 成本時，用同程序的 health 比較較合適。遊戲 state 負載的 outlier 是該版本與當次窗口的結果，不是一般效能保證。

Windows 上 stdout 堵住的終止流程見 [[windows-stdout-backpressure-termination]]。
