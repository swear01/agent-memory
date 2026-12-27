---
title: pgrep -f 用了 [f]oo 仍永遠等不完：比對到父層 launcher
scope: tools/shell
status: active
updated: 2026-12-28
tags: [pgrep, pkill, ssh, watcher, background, launcher]
---

# `pgrep -f` 用了 `[f]oo` 仍比對到父層 launcher

- 父層 launcher 的命令列本來就有字面字串，所以字元類別 `[r]un_matrix` 救不了。
- 錨定真正程序的開頭：`pgrep -f '^python3 scripts/run_matrix.py'`，可同時排除 waiter 和外層 shell。或直接等 PID。
