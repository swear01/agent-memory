---
title: DVLab 五台個人 user-slice 記憶體上限（100G/110G）與額度頂滿時常駐服務卡住
scope: machines/hapi-fleet
tags: [systemd, cgroup, memory, user-slice, nfs, fleet]
status: active
created: 2026-12-21
updated: 2026-12-22
---

# 每台主機各自按帳號限制 RAM

自 2026-12-21 起，zeus、mazu、athena、cthulhu、valkyrie 在 `/etc/systemd/system/user-.slice.d/50-dvlab-memory.conf` 設定 `[Slice]` 的 `MemoryHigh=100G` 和 `MemoryMax=110G`。同一 UID 的登入 session 和 user services 在該機共用額度。保留全機 earlyoom。

豁免：root、zeus 的 postgres（113）、其餘四台的 gdm-greeter（60578），以 `user-<UID>.slice.d/` 下同名連結指向 `/dev/null`。新建的登入 slice 預設也會套用。獨立在 system.slice 的服務不計入。

- 作業變慢或消失時，先看 `/proc/<PID>/cgroup` 和 `/sys/fs/cgroup/user.slice/user-<UID>.slice/memory.events`。觀察 high、max 和 oom_kill 計數變化，再對照 kernel 與 earlyoom 日誌。[核心文件](https://docs.kernel.org/admin-guide/cgroup-v2.html#memory) 說明回收、節流及 OOM 行為。
- 變更前先查各帳號 memory.current，避免收緊上限直接觸發 OOM。五台實測用 `systemctl daemon-reload` 即可更新現有 slice。全機 daemon-reload 會讓執行中 Docker 容器失去禁用 swap 的設定，有 Docker 作業時先看 [[docker-memswap-daemon-reload]]。讀回 memory.high 和 memory.max 應分別為 107374182400、118111600640，父層 user.slice 維持 max。
- 單一帳號上限無法保證多人同時滿載時仍有可用 RAM。

## 額度頂滿時，常駐服務會卡住而不是退出

mazu 上一個 Innovus CTS job 漲到約 95 GiB，把帳號的 100G 額度用滿。同額度的 HAPI hub、tunnel、runner 卡在 `D`（`folio_wait_bit_common`）一個多小時，外網回 530。核心一直回收它們的執行檔頁面，再從 NFS 重讀。程序沒有退出，所以 `Restart=always` 沒有作用。

- 判斷：帳號 slice 的 `memory.current` 貼著 `memory.high`，且 NFS READ 很多、CPU 時間幾乎不動。先找用量最大的 job，不要先懷疑 NAS。
- 要留在額度內又不被拖死：用 system unit，設 `Slice=user-<UID>.slice` 和 `MemoryMin=`，執行檔放本機磁碟。它必須是該 slice 的直接子項；user unit 隔著 `user@.service`，上層沒有設保護時 `MemoryMin` 無效。
- 對照測試（1G 額度加吃記憶體的程序）：沒保護的程序卡死，有 `MemoryMin` 的 p99 為 0.7 ms、major fault 為 0。
- 不做 `daemon-reload` 也能裝新 unit：寫入 `/etc/systemd/system`、停掉同名的 transient unit、`touch /etc/systemd/system`，再 `start` 和 `enable --no-reload`。沒有 `touch` 時遇過 `Unit not found`。
- `/var/tmp` 有 30 天清理，長駐服務的檔案要在 `/etc/tmpfiles.d/` 用 `x` 排除。
