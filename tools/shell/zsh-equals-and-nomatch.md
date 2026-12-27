---
title: "macOS 的 zsh 執行 bash 寫法：變數不分詞的怪錯誤、path 與 status 變數、沒有 setsid"
scope: tools/shell
status: active
updated: 2026-12-28
tags: [zsh, macos, word-splitting, ssh]
---

# macOS 的 zsh 執行 bash 寫法

| 錯誤訊息 | 原因 | 改法 |
| --- | --- | --- |
| `keyword batchmode extra arguments at end of line` | `O="-o BatchMode=yes"; ssh $O host`：未加引號的變數不會拆成多個字 | 陣列 `O=(-o BatchMode=yes); ssh "${O[@]}" host`，或把選項寫進 `~/.ssh/config` |
| `no such file or directory: ssh -o …`；放在 `timeout` 後面是 exit 127 | `S="ssh -o …"; $S host`：同上 | 同上 |
| `hostname contains invalid characters` | `for p in "hostA jobA"; do set -- $p; ssh $1`：`$1` 是整串，`$2` 是空的 | `${=p}`，或交給 `bash -c` |
| `command not found: curl`，之後 `head`、`rm` 也都找不到 | 迴圈變數叫 `path`；zsh 的 `path` 與 `PATH` 綁在一起 | 改用 `p`、`route` |
| `read-only variable: status` | `status` 是唯讀的特殊參數，`status=1` 和 `local status=1` 都失敗；主要工作可能已完成，後面的檢查卻沒跑 | 改用 `rc`、`exit_code` |

- **不分詞也會無聲出錯。** 兩個 PID 放在同一個字串傳給 `kill`，舊程序沒停，實驗因此作廢。整串參數變成一個檔名，benchmark 讀檔失敗立刻結束，看起來像跑得很快。用陣列，並檢查 exit code 與程序是否真的退出。
- macOS 沒有 `setsid`，照抄 `nohup setsid …` 不會啟動。啟動後確認 PID 和 log 真的出現。
