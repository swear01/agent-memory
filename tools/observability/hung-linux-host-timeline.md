---
title: Linux 主機卡死重開後還原時間線：最後一筆 journal 不是當機時間
scope: tools/observability
status: active
updated: 2026-12-28
tags: [ssh, nfs, nis, journald, sysstat, cgroup, hang]
---

- 用 sudo 讀 `journalctl --list-boots` 和 `journalctl -b -1`，再對照 `/var/log/syslog`、`/var/log/kern.log`（含輪替檔）。一般使用者看到的 journal 可能早好幾天就停了；文字紀錄也可能比 journal 晚幾小時。**不要把最後一筆 journal 當成當機時間。**
- 先分清是主機還是 NAS：從掛同一 NFS 來源的另一台主機交叉比對。
- 記憶體壓力、NFSv4 狀態恢復失敗、RPC 逾時與 SUNRPC worker 阻塞常一起出現。沒有明確的 OOM kill 紀錄時，不能斷定是哪個工作或 NAS 引起。

預防：保護 SSH 與名稱查詢服務，見 [讓重負載服務不拖垮 SSH](../systemd/protect-ssh-from-heavy-service.md)。

私人細節：用 qmd.sh --private 搜尋「卡死時間線 NIS 逾時」
