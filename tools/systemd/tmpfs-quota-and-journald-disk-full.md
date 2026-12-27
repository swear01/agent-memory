---
title: "tmpfs 的 df 用量比 du 多好幾 GB：Innovus 已刪除但仍開著的暫存檔"
scope: tools/systemd
status: active
updated: 2026-12-28
tags: [tmpfs, usrquota, Disk quota exceeded, innovus]
---

# tmpfs 的 df 用量比 du 多好幾 GB

- 可能是已刪除但程序仍開著的暫存檔，程序結束才釋放（四個 Innovus 共占約 8 GB）。這類空間也算進記憶體，估計同時能跑幾個工作時要加上。
- `/tmp` 是帶 `usrquota` 的 tmpfs 時會報 `Disk quota exceeded`，`df` 看不出來。每個帳號的實際用量可用 `quotactl_fd` 的 `Q_GETQUOTA` 查。

私人細節：用 qmd.sh --private 搜尋「磁碟壓力 worktree journal」
