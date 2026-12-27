---
title: chkdsk 回 Access denied 時，用 Repair-Volume 做線上掃描
scope: tools/windows
status: active
updated: 2026-12-28
tags: [windows, chkdsk, repair-volume, smart]
---

# chkdsk 回 Access denied

**症狀：** 已提升權限的 PowerShell 執行 `chkdsk.exe` 仍回 Access denied。

**做法：** 不要改系統檔案的 ACL。改用 `Repair-Volume -DriveLetter C -Scan`，這是線上掃描，不必重開機。

**檢查：** 從事件記錄讀 Chkdsk 事件 26226，確認掃描結果，以及它是線上而不是離線掃描。

私人細節：用 `qmd.sh --private` 搜尋「死機 PowerToys」
