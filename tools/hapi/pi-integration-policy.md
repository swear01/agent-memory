---
title: HAPI 的 Pi 整合：貼合 Pi 原生功能，只支援新版 Pi
scope: tools/hapi
tool: hapi
status: active
updated: 2026-12-12
tags: [hapi, pi, parity, legacy, mcp]
---

使用者 2026-12-12 決定的方向，改 HAPI 的 Pi 整合或回應上游提問時照做：

- **只支援新版 Pi。** 不為舊版 Pi（例如沒有內建 MCP、`registerMcpServer` 的版本）加相容程式或備援路線。上游有人要求支援舊版時，回覆「只支援新版」。#2418 的舊版直接註冊備援目前保留，但不再擴充。
- **貼合 Pi 原生有的東西，不替它發明模式。** HAPI 的目標是各 agent 體驗接近，但 Pi 本來沒有權限模式和 plan 模式，就不在 HAPI 層硬加。Pi 已經原生具備或由 bundled extension 提供的功能（`hapi_change_title` 和原生 session 名稱同步、`hapi_display_image`、`$skill`），不再重複接 HAPI 的同名 MCP 工具。
- **HAPI 自己的工具在 Pi 沒有對應時要補上。** #2312 只給了 4 個 peer 工具；其他（`display_media`、`display_video`、`session_job`、`session_waiting`、`link_pr`）見 [tiann/hapi#2905](https://github.com/tiann/hapi/issues/2905)。
- `waitForReply`（caller 模式）原本排除 Pi，因為 Pi launcher 一輪結束時不送 `ready`；修法是補送 `ready`，不是要使用者改用 `replyVia: "hub"`。
- 不跟進 PR #2236（Pi 原生 TUI 共享，NightWatcher314 的草稿）。

相關：[[peer-cli-0-35-command-changes]]、[[codex-fleet-peer-protocol]]。
