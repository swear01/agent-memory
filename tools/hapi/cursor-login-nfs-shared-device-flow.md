---
title: Cursor Agent 登入失效（unauthenticated、unable to fetch user details）與 device flow 的細節
scope: tools/hapi
status: active
confidence: high
created: 2026-11-17
updated: 2026-12-28
tags:
  - cursor-agent
  - login
  - nfs
  - hapi
---

`cursor-agent update` 回 `[unauthenticated]`、`cursor-agent status` 顯示 `Logged in (unable to fetch user details)`，代表 `~/.config/cursor/auth.json` 的 token 已死，要重新登入。只想更新版本時，官方安裝器 `curl -fsSL https://cursor.com/install | bash` 仍可用。

先 `cursor-agent logout`，再 `NO_OPEN_BROWSER=1 cursor-agent login`（遠端要用 `ssh -tt`）。印出的一次性網址約 15 分鐘逾時。共用 home 的主機登入一次即可。登入後用 `cursor-agent status` 加 `cursor-agent -p --model grok-4.7-low "say ok"` 驗證。
