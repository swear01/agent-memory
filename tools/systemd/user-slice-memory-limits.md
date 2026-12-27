---
title: 用 user slice 限制每個帳號的記憶體，並保護同帳號的常駐服務
scope: tools/systemd
status: active
updated: 2026-12-28
tags: [systemd, cgroup, memory, user-slice, MemoryHigh, MemoryMin, nfs]
---

# 限制每個登入帳號的記憶體

`/etc/systemd/system/user-.slice.d/<name>.conf` 會套用到每個 `user-<UID>.slice`（cgroup v2；v1 不支援 `MemoryHigh` 和 `MemoryMin`）：

```ini
[Slice]
MemoryHigh=100G
MemoryMax=110G
```

- 套用前先看各帳號的 `memory.current`，已接近或超過新上限時會直接觸發 OOM。
- 豁免某個 UID：在 `user-<UID>.slice.d/` 放同名檔案，連到 `/dev/null`。
- `daemon-reload` 會更新現有的 slice，但也會影響 Docker 容器的 swap 限制，先看 [這篇](../docker/swap-limit-lost-after-daemon-reload.md)。

## 服務卡住卻沒有退出

**症狀：** 同帳號的一個大工作把額度用滿後，常駐服務全部沒回應，行程狀態 `D`，停在 `folio_wait_bit_common`。`Restart=always` 沒作用，因為程序沒有退出。

**原因：** 核心一直回收服務執行檔的頁面，再從 NFS 重讀。

**判斷：** slice 的 `memory.current` 貼著 `memory.high`，NFS READ 很多，CPU 時間幾乎不動。先找用量最大的工作，不要先懷疑 NAS。

**做法：** 改成 system unit，設 `Slice=user-<UID>.slice` 加 `MemoryMin=`，執行檔放本機磁碟。它必須是該 slice 的直接子項；user unit 隔著 `user@.service`，上層沒有保護時 `MemoryMin` 無效。在 1 GiB 額度下對照測試：沒保護的卡死，有 `MemoryMin` 的 p99 延遲 0.7 ms、沒有 major fault。

## 沒有 OOM、RSS 很低，讀大檔卻很慢

檔案快取也算進 `MemoryMax`。唯讀驗證 83.6 GB 的 SQLite 時上限 32 GiB：`memory.current` 貼著上限，其中約 34 GB 是 file cache、anon 只有 86 MB，`workingset_refault_file` 很大，oom 是 0。看 `memory.stat`、`memory.events` 分清楚；主機還有空閒記憶體時，可直接提高執行中服務的上限，不必重啟。加速幅度沒有量。

## 不做 daemon-reload 裝新 unit

寫入 `/etc/systemd/system`，停掉同名的 transient unit，`touch /etc/systemd/system`，再 `systemctl start` 和 `systemctl enable --no-reload`。沒有 `touch` 時曾回 `Unit not found`。

常駐服務的檔案若放在 `/var/tmp`，要在 `/etc/tmpfiles.d/` 用 `x` 排除，否則 30 天後會被清掉。

[核心的 cgroup v2 記憶體文件](https://docs.kernel.org/admin-guide/cgroup-v2.html#memory)

私人細節：用 `qmd.sh --private` 搜尋「user-slice 上限 earlyoom」。
