---
title: dvlab 主機的 login shell 讓 python3 解析到 Miniconda
scope: machines
status: active
updated: 2026-12-20
---

在 athena、valkyrie、mazu 上，同一個 `python3` 會依啟動方式指到不同的 3.14 build。症狀：各機批次的直譯器不一致，或 `os.pidfd_open`、`memfd_create` 之類的函式在某一台不存在。

- 原因：`/etc/profile.d/dvlab-env.sh` 把 `/opt/miniconda/bin` 排到 PATH 前面，所以 `bash -lc` 與繼承 login 環境的程序（含部分 agent session 啟動的 `hapi job`）拿到 Miniconda。非 login 的 ssh 指令拿到 Ubuntu `/usr/bin/python3`。
- 做法：要固定直譯器的啟動腳本寫 `/usr/bin/python3`，不靠 PATH。
- 查證：`readlink /proc/<pid>/exe` 看執行中程序實際用的直譯器。
- aig-lab 的對應修正：<https://github.com/swear01/aig-lab/pull/58>
