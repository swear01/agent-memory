---
title: Cursor agent 的 Shell 全部回 spawn /bin/bash ENOENT
scope: tools/cursor
status: active
updated: 2026-12-28
tags: [cursor, shell, ENOENT, subagent, cwd]
---

多半發生在剛刪掉幾個專案目錄之後，可能是工作目錄已不存在（未驗證）。有的重試後恢復，有的整個 session 都不能用。

**沒用的做法**：改用 `/bin/sh -c`、`/usr/bin/python3`、背景 shell，或用 Cursor hook 代跑。`Delete` 工具不收目錄（`Path is not a file (directory)`）。

**做法**：指定存在的 `working_directory` 重試一次，仍失敗就換新的 session 或一般終端機。
