---
title: Zeus SSH 無 banner、NIS 逾時後，如何還原卡死時間線
scope: machines/zeus
status: active
updated: 2026-12-21
---

Zeus 的 SSH 若 TCP 已建立但收不到版本字串，尚未進入帳號驗證。區分 NAS 與主機：Zeus LAN 為 `192.168.1.201`；`.200` 是 `/home` 和 `/apps` 的 NFS 來源，不是 Zeus。開機後從 mazu 可用 `ssh -o BatchMode=yes swear02@140.112.171.138`，先核對 `hostname`、`sudo -n id -u` 和開機時間。舊 Dashboard PID 不可用來處理重開後的新工作。

- 用 sudo 讀 `journalctl --list-boots` 和 `journalctl -b -1`，再對照 `/var/log/syslog` 及 `/var/log/kern.log`（含輪替檔）。2026-12-21 一般使用者只看得到 12/19 的最後一筆；系統 journal 到 06:10，文字紀錄仍有 09:19 的 NFS 逾時。不要把最後一筆 journal 當成當機時間。
- `sar -S`、`-r ALL`、`-q ALL`、`-n NFS` 搭配 `-f /var/log/sysstat/saDD` 查前次開機，不用重開後的 `free` 推斷事前 swap。該次 05:30 最後樣本 swap 總量為零；05:46 起 journald 報記憶體壓力，之後 NFSv4 狀態恢復失敗、RPC 逾時及 SUNRPC worker 阻塞。沒有明確 OOM kill 證據；不能由此斷定是哪個工作或 NAS 引起。交叉比對同掛載的 mazu 再判斷故障範圍。
