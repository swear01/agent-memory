---
title: Zeus SSH 無 banner、NIS 逾時後，如何還原卡死時間線
scope: machines/zeus
status: active
updated: 2026-12-21
---

Zeus 的 SSH 若 TCP 已建立但收不到版本字串，尚未進入帳號驗證。區分 NAS 與主機：Zeus LAN 為 `192.168.1.201`；`.200` 是 `/home` 和 `/apps` 的 NFS 來源，不是 Zeus。開機後從 mazu 可用 `ssh -o BatchMode=yes swear02@140.112.171.138`，先核對 `hostname`、`sudo -n id -u` 和開機時間。舊 Dashboard PID 不可用來處理重開後的新工作。

- 2026-12-21 以 `systemctl set-property` 持久化保護 SSH 與 NIS 查詢路徑：`ssh.service`、`ypserv.service`、`ypbind.service`、`rpcbind.service` 的 `CPUWeight=500`，`MemoryLow` 依序為 256、128、32、32 MiB，父層 `system.slice` 只設 `MemoryLow=448M`。檔案在 `/etc/systemd/system.control/<unit>.d/`，檢查 `systemctl show` 和 `/sys/fs/cgroup/system.slice/<unit>/{cpu.weight,memory.low}`；已用全新 SSH 連線和 mazu 的 `ypmatch` 驗證，未重啟。這是同層競爭權重和軟性回收保護，不是硬保留；登入後移至 `user.slice` 的工作不享有服務權重，不防 NFS 阻塞。
- 用 sudo 讀 `journalctl --list-boots` 和 `journalctl -b -1`，再對照 `/var/log/syslog` 及 `/var/log/kern.log`（含輪替檔）。2026-12-21 一般使用者只看得到 12/19 的最後一筆；系統 journal 到 06:10，文字紀錄仍有 09:19 的 NFS 逾時。不要把最後一筆 journal 當成當機時間。
- `sar -S`、`-r ALL`、`-q ALL`、`-n NFS` 搭配 `-f /var/log/sysstat/saDD` 查前次開機，不用重開後的 `free` 推斷事前 swap。該次 05:30 最後樣本 swap 總量為零；05:46 起 journald 報記憶體壓力，之後 NFSv4 狀態恢復失敗、RPC 逾時及 SUNRPC worker 阻塞。沒有明確 OOM kill 證據；不能由此斷定是哪個工作或 NAS 引起。交叉比對同掛載的 mazu 再判斷故障範圍。
