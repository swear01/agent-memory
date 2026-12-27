---
title: ssh 背景啟動遠端工作仍不返回，以及收尾時漏掉殘留程序
scope: tools/ssh
status: verified
updated: 2026-12-28
tags: [ssh, setsid, nohup, background, ControlMaster]
---

**症狀：** `ssh host "setsid nohup cmd >/dev/null 2>&1 </dev/null &"` 的重導向都寫了，仍卡住不返回，agent 的工具呼叫一直等到逾時。

**做法：**
- 背景啟動要讓本地 ssh 也脫離：`ssh -f -n -o ControlPath=none host "cd DIR && setsid nohup bash -c '...' >/dev/null 2>&1 </dev/null &"`。少了 `-f -n` 時 ssh 會等遠端 channel 關閉。共用的 ControlMaster 也可能讓 ssh 掛住，所以關掉。
- 收尾找殘留程序時，用工作目錄比對（`readlink /proc/<pid>/cwd`），不要只比對指令文字；會漏掉用相對路徑啟動的等待腳本、派工程式和 EDA 子程序。
