---
title: HAPI 的 Pi 整合：貼合 Pi 原生功能，只支援新版 Pi
scope: tools/hapi
tool: hapi
status: active
updated: 2026-12-13
tags: [hapi, pi, parity, legacy, mcp]
---

使用者 2026-12-12 決定的方向，改 HAPI 的 Pi 整合或回應上游提問時照做：

- **只支援新版 Pi。** 不為舊版 Pi（例如沒有內建 MCP、`registerMcpServer` 的版本）加相容程式或備援路線。上游有人要求支援舊版時，回覆「只支援新版」。#2418 的舊版直接註冊備援目前保留，但不再擴充。
- **貼合 Pi 原生有的東西，不替它發明模式。** HAPI 的目標是各 agent 體驗接近，但 Pi 本來沒有權限模式和 plan 模式，就不在 HAPI 層硬加。Pi 已經原生具備或由 bundled extension 提供的功能（`hapi_change_title` 和原生 session 名稱同步、`hapi_display_image`、`$skill`），不再重複接 HAPI 的同名 MCP 工具。
- **HAPI 自己的工具在 Pi 沒有對應時要補上。** #2312 只給了 4 個 peer 工具；其他（`display_media`、`display_video`、`session_job`、`session_waiting`、`link_pr`）見 [tiann/hapi#2905](https://github.com/tiann/hapi/issues/2905)。
- `waitForReply`（caller 模式）原本排除 Pi，因為 Pi launcher 一輪結束時不送 `ready`。**不要用精準的 `ready` 來修派工回覆**：Pi 不把 lifecycle 綁到觸發它的 prompt，#2907 在 launcher 判斷 `ready` 時機，修了 6 輪 bot review 仍有時序邊角，已關閉。2026-12-13 使用者同意拆成兩件：
  - 派工回覆：flavor 不在 `PEER_REPLY_FLAVORS` 時，caller 模式自動改走 hub receipt（hub 看 `thinking`，每種 agent 都適用）。見 tiann/hapi#2914。
  - 推播「做完了」：不要從 Pi launcher 送 `ready`（同樣會一直遇到時序邊角，還會影響標題判斷）。改由 hub 的 NotificationHub 在 Pi 的 `thinking` 從 true 變 false 時推播。見 tiann/hapi#2915。標題建議本來就走 `thinking` 轉換，Pi 一直都有。
- 不跟進 PR #2236（Pi 原生 TUI 共享，NightWatcher314 的草稿）。

相關：[[peer-cli-0-35-command-changes]]、[[codex-fleet-peer-protocol]]。
