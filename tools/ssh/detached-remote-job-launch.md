---
title: 遠端長時間工作用 ssh -f -n 加 setsid 脫離，pkill -f 別匹配到自己
scope: tools/ssh
status: verified
updated: 2026-12-18
tags: [ssh, setsid, nohup, pkill, background]
---

**症狀：** `ssh host "setsid nohup cmd >/dev/null 2>&1 </dev/null &"` 仍卡住不返回，agent 的工具呼叫一直等到逾時；或 `ssh host 'pkill -f "hypck/run.sh"'` 執行後 ssh 立即斷線、遠端什麼都沒殺完。

**做法：**
- 背景啟動要讓本地 ssh 也脫離：`ssh -f -n -o ControlPath=none host "cd DIR && setsid nohup bash -c '...' >/dev/null 2>&1 </dev/null &"`。少了 `-f -n` 時 ssh 會等遠端 channel 關閉。共用的 ControlMaster 也可能讓 ssh 掛住，所以關掉。
- 停掉工作優先用 PID：`P=$(pgrep -f "chain[.]sh"); kill $P`。`pkill -f PATTERN` 會比對遠端 `bash -c` 的完整命令列，而那條命令列本身就含有 PATTERN，於是先殺掉自己的 shell。要用 pattern 時，加一個字元類別讓它不會匹配自身字串，例如 `pkill -f "retry[-]x"`。
- 共用主機上 `pkill -x abc`／`pkill -x timeout` 對別人的程序會回 `Operation not permitted`，這是預期；只停自己啟動的程序。

**檢查：** 啟動後立刻 `ssh host 'pgrep -fa PATTERN | head'` 看到工作在跑，本地 ssh 已返回；停止後 `pgrep -c -x abc` 為 0（或只剩別人的）。

2026-12-18 在 athena／valkyrie／cthulhu 跑 hyp 的 CEC 鏈時遇到上述兩個問題。
