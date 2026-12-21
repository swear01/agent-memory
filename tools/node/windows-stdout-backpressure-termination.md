---
title: Windows 上 stdout backpressure 可能堵住 Node CLI 的終止流程
scope: tools/node
tool: nodejs
status: active
created: 2026-12-21
updated: 2026-12-22
tags: [nodejs, windows, stdout, backpressure, signal, shutdown]
---

# 父程序停止讀取 stdout 時，終止流程可能被堵住

症狀：父程序停止讀取 stdout pipe，子程序回應約 2 MiB 時，Windows／Node.js 24.19.0 下 `process.stdout.write()` 會阻塞 JavaScript 執行緒。

- 改用非同步 `fs.write()` 可讓 JavaScript 的 signal handler 繼續執行。
- 但 `process.exit()` 仍可能等待堵住 pipe 的 worker，不能承諾立即退出。

處理方式：

- 專用 CLI 在 EOF 時正常排空。
- 收到明確的 SIGINT／SIGTERM 時，handler 先同步關閉 HTTP client，再只終止自身 PID。Windows 用 `process.kill(process.pid, 'SIGKILL')`，該環境的 exit code 為 1；Unix 為 130／143。
- 這種放棄待輸出結果的終止策略只適用於允許丟棄未送出輸出的程序，不要套用到需要完成持久化的程序。
- 測試直接觸發已註冊的 handler；這不代表所有 Windows console 或 signal 傳遞方式都相同。
