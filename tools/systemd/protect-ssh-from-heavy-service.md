---
title: 小主機上讓重負載服務不拖垮 SSH：哪些 systemd 設定真的生效
scope: tools/systemd
status: active
updated: 2026-12-28
tags: [systemd, cgroup, ssh, CPUWeight, IOWeight, MemoryMin, memory_recursiveprot, OOMScoreAdjust]
---

# 小主機上讓重負載服務不拖垮 SSH

情境：cgroup v2、2 核、12 GB RAM，一個批次型服務和 SSH 同機。`systemctl show` 顯示的值不代表核心有照做，要讀 cgroup 與 `/proc`。以上保留沒有做過壓力測試。

- **IO：** `IOWeight=20` 會寫進 `io.weight`，但磁碟排程器是 `mq-deadline` 且沒啟用 iocost 時沒有作用。先看 `/sys/block/<disk>/queue/scheduler`；真要限制就用 `IOReadBandwidthMax`／`IOWriteBandwidthMax`。
- **OOM：** `ssh.service` 的 `OOMScoreAdjust` 顯示 0，sshd 主程序的 `/proc/<pid>/oom_score_adj` 其實是 -1000，以後者為準。這只防被殺，不防卡頓：swap 還沒用完時核心不會 OOM，那段時間可能已經登不進去。
- **記憶體保留：** 對 `ssh.service`、`systemd-logind.service`、`dbus.service` 設 `MemoryMin`，上層的 `system.slice` 和 `user.slice` 也要設，否則沒有作用。確認 cgroup2 掛載有 `memory_recursiveprot`。套用時不必重啟這些服務；讀回 `memory.min`。
- 用目錄服務登入的主機，另外保護 `ypbind.service`、`rpcbind.service`。`systemctl set-property` 會寫到 `/etc/systemd/system.control/<unit>.d/`。`CPUWeight`、`MemoryLow` 只是競爭權重與軟性保護，登入後移到 `user.slice` 的工作不受保護，也擋不住 NFS 阻塞。設完開一條全新的 SSH 連線驗證。
- **沒有上限的鄰居：** 另一個沒設 `MemoryMax`、`MemorySwapMax` 的服務（例如程序管理器底下的一整批 agent）仍能吃滿 swap。看各 unit 的 `memory.swap.peak` 找出它。
- `StartLimitIntervalSec` 要放 `[Unit]`；放在 `[Service]` 時，`systemctl show` 的 `StartLimitIntervalUSec` 仍是原值。

每帳號上限與常駐服務卡死見 [user slice](user-slice-memory-limits.md)。

私人細節：用 `qmd.sh --private` 搜尋「SSH 斷掉 救援 記憶體上限」。
