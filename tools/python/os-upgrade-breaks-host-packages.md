---
title: 裸 python3 指到別的版本：login shell 用到 Miniconda、os.pidfd_open 不存在、help 雜湊不合
scope: tools/python
status: active
updated: 2026-12-28
tags: [python, reproducibility, miniconda, PATH, argparse, hash]
---

# 不要依賴系統 python3

## login 與非 login shell 的 `python3` 不同

症狀：各機批次的直譯器不一致，或 `os.pidfd_open`、`memfd_create` 之類的函式只在某些環境不存在。版本號相同（例如都是 3.14）也可能是不同的 build。

- 原因：`/etc/profile.d/*.sh` 把 Miniconda 的 `bin` 排到 PATH 前面。`bash -lc` 和繼承 login 環境的背景程序拿到 Miniconda，非 login 的 `ssh host cmd` 拿到 `/usr/bin/python3`。
- 需要固定直譯器的啟動腳本寫絕對路徑，不靠 PATH。用 `readlink /proc/<pid>/exe` 看執行中程序實際用的直譯器。

## 稽核報 `--help` 輸出改變，腳本其實沒改

資料集的來源紀錄存了產生腳本 `--help` 的 hash。稽核跑了三小時後報 23 個「runner preflight output changed」，實際只是 Python 3.10 與 3.14 的 argparse 對 usage 行換行不同。

- 不要把 `--help` 的文字當成腳本身分。改記腳本內容的 hash 和直譯器版本（未驗證）。
- 已有這種紀錄時，先用當初的 Python 版本重算一次。便宜的檢查放在逐檔 hash 之前跑。

私人細節：用 `qmd.sh --private` 搜尋「工具鏈路徑」。
