---
title: pi 的 /compact 回 Nothing to compact，或升級後舊 session 仍沒反應
scope: tools/pi
status: active
updated: 2026-12-28
tags: [pi, compaction, hapi, rpc]
---

- **`Nothing to compact (session too small)`**（pi 0.84.1）：session 不滿 `keepRecentTokens`（預設 20,000）。要壓縮小 session，在 `~/.pi/agent/settings.json` 調小 `compaction.keepRecentTokens` 再重開 pi（未實測）。
- **`--mode rpc` 不解析斜線指令。** 前端要攔截 `/compact`，改送 RPC 的 `compact`。
- 升級並重啟 HAPI runner 不會換掉已在跑的 session 程序，所以舊 session 的 `/compact` 仍無效。先比對 session 啟動時間和 binary 的 mtime，再判斷是不是沒修好；要用新功能就重開 session。
