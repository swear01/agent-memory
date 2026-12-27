---
title: Windows Node.js 24 的 fetch 打本機 API 每次約 15 ms：Undici idle socket validation
scope: tools/node
tool: nodejs
status: active
updated: 2026-12-22
---

症狀：在 Windows、Node.js 24.19.0（內建 Undici 7.29.0）上，同一本機 health endpoint 用 `fetch` 約 15 ms，`node:http` keep-alive 不到 1 ms。

等待在 client 送出之前，不是 server 或新連線（fetch 全程重用同一個 local port）。追蹤 `undici:request:create` 與 `undici:client:sendHeaders`，等待落在兩者之間：fetch 每次都經過 `scheduleIdleSocketValidation`，它用 `setTimeout(callback, 0)`，pending 時 `resumeH1` 暫停重用 idle socket。這不證明 Windows kernel timer 是成因。

- 改 header（預設 fetch、明確 Connection keep-alive、帶 AbortSignal）後仍約 15 ms，不是修法。改用 `node:http` 加自有的 keep-alive Agent 可避開。
- 不是所有 fetch／Node／Windows 都固定慢約 16 ms；另一程序曾量到約 1 ms。升級後重新量測。
- 核對 Node 實際打包的 source，不要只依 `process.versions.undici` 找同名 upstream tag；兩者可能有不同補丁。
- 換 transport 時，socket inactivity timeout 不能代表完整 deadline；要涵蓋 socket queue 與 response body。

Windows 上 stdout 堵住的終止流程見 [windows stdout backpressure termination](windows-stdout-backpressure-termination.md)。
