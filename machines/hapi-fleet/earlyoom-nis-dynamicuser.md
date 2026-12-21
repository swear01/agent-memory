---
title: DVLab 五台的個人記憶體上限與 earlyoom 的 NIS 啟動問題
scope: machines/hapi-fleet
tags: [earlyoom, systemd, nis, oom, fleet, docker, swap, runc]
status: active
created: 2026-11-04
updated: 2026-12-22
---

## 有 Docker 作業時先查 swap 再重載 systemd

2026-12-21 在 athena、valkyrie、mazu 套用登入帳號 RAM 上限時，全機 `systemctl daemon-reload` 使正在跑的 Docker 容器失去禁用 swap 的設定。容器在 system.slice，觸發點是全機重載。見 [opencontainers/cgroups #74](https://github.com/opencontainers/cgroups/issues/74) 和 [修正 #78](https://github.com/opencontainers/cgroups/pull/78)。

- 重載或升級套件前，對 `docker inspect` 中 `HostConfig.MemorySwap == HostConfig.Memory > 0` 的執行中容器，用完整 ID 比對 `/sys/fs/cgroup/system.slice/docker-<ID>.scope/memory.swap.max` 和 `systemctl show docker-<ID>.scope -p MemorySwapMax`。若前者 0、後者 infinity，等作業結束再重載。若前者已是 max，保留異常紀錄，後來改回 0 無法證明整段執行符合限制。
- 三台的 runc 1.5.3 內含 opencontainers/cgroups v0.1.0。Mazu 檢查候選 containerd.io 2.4.3 仍相同。換版後要查內含依賴並用臨時容器驗證兩層都是 0。Mazu 的臨時容器實測 `--memory=64m --memory-swap=64m` 仍有落差，加 `--annotation 'org.systemd.property.MemorySwapMax=uint64 0'` 後兩層與 transient scope 檔都為 0。未在作業中重載測試，不要為單一作業修改全機 Docker 預設。

## 每台主機各自按帳號限制 RAM

2026-12-21 起，zeus、mazu、athena、cthulhu、valkyrie 在 `/etc/systemd/system/user-.slice.d/50-dvlab-memory.conf` 設定 `[Slice]` 的 `MemoryHigh=100G` 和 `MemoryMax=110G`。同一 UID 的登入 session 和 user services 在該機共用額度。保留全機 earlyoom。root、zeus 的 postgres（113）、其餘四台的 gdm-greeter（60578）以 `user-<UID>.slice.d/` 下同名連結指向 `/dev/null` 豁免。新建的登入 slice 預設也會套用。獨立在 system.slice 的服務不計入。

- 作業變慢或消失時，先看 `/proc/<PID>/cgroup` 和 `/sys/fs/cgroup/user.slice/user-<UID>.slice/memory.events`。觀察 high、max 和 oom_kill 計數變化，再對照 kernel 與 earlyoom 日誌。[核心文件](https://docs.kernel.org/admin-guide/cgroup-v2.html#memory) 說明回收、節流及 OOM 行為。
- 變更前先查各帳號 memory.current，避免收緊上限直接觸發 OOM。五台實測用 `systemctl daemon-reload` 即可更新現有 slice。讀回 memory.high 和 memory.max 應分別為 107374182400、118111600640，父層 user.slice 維持 max。單一帳號上限無法保證多人同時滿載時仍有可用 RAM。

### 額度頂滿時，常駐服務會卡住而不是退出

2026-12-21 mazu 上一個 Innovus CTS job 漲到約 95 GiB，把帳號的 100G 額度用滿。同額度的 HAPI hub、tunnel、runner 卡在 `D`（`folio_wait_bit_common`）一個多小時，外網回 530。核心一直回收它們的執行檔頁面，再從 NFS 重讀。程序沒有退出，所以 `Restart=always` 沒有作用。

- 判斷：帳號 slice 的 `memory.current` 貼著 `memory.high`，且 NFS READ 很多、CPU 時間幾乎不動。先找用量最大的 job，不要先懷疑 NAS。
- 要留在額度內又不被拖死：用 system unit，設 `Slice=user-<UID>.slice` 和 `MemoryMin=`，執行檔放本機磁碟。它必須是該 slice 的直接子項；user unit 隔著 `user@.service`，上層沒有設保護時 `MemoryMin` 無效。
- 對照測試（1G 額度加吃記憶體的程序）：沒保護的程序卡死，有 `MemoryMin` 的 p99 為 0.7 ms、major fault 為 0。
- 不做 `daemon-reload` 也能裝新 unit：寫入 `/etc/systemd/system`、停掉同名的 transient unit、`touch /etc/systemd/system`，再 `start` 和 `enable --no-reload`。沒有 `touch` 時遇過 `Unit not found`。
- `/var/tmp` 有 30 天清理，長駐服務的檔案要在 `/etc/tmpfiles.d/` 用 `x` 排除。

## earlyoom 與 NIS

2026-11-04 經使用者同意，用 `su_<host>` + `sudo -n` 在 valkyrie、cthulhu、mazu、zeus 裝 earlyoom，並停用 systemd-oomd。起因是 valkyrie 記憶體耗盡整台卡死，systemd-oomd 沒擋住。

- 設定 `/etc/default/earlyoom`：`-m 5 -s 100 -r 3600`；`--avoid` sshd、systemd*、dockerd、containerd*、tailscaled、hapi、Xorg；`--prefer` abc、gpuls*、dc_shell*、genus*。2026-12-21 起五台的 `--prefer` 都另含 `innovus.*`（comm 為 `innovus`、`innovus_`），門檻仍為 5%。改 `/etc/default/earlyoom` 後只需 `systemctl restart earlyoom`，不用 daemon-reload；重啟後幾秒內顯示 `(earlyoom)` 屬正常；備份 `/etc/default/earlyoom.bak-20261221-innovus`。
- 坑：valkyrie、cthulhu、mazu 的 `/etc/nsswitch.conf` 的 passwd 那行是 `files nis sss systemd`。Ubuntu 的 earlyoom unit 用 `DynamicUser=true` 加 `PrivateNetwork=true`。systemd 在 exec 前分配動態使用者時會查 NSS，NIS 要連 本機 rpcbind（port 111），但在空的 network namespace 裡 SYN 永遠沒回應，行程一直停在 `(earlyoom)`，`systemctl restart` 要等 90 秒逾時。`systemctl is-active` 仍顯示 active，容易誤判。
- 解法：drop-in `/etc/systemd/system/earlyoom.service.d/nis.conf` 寫 `[Service]` `DynamicUser=no`，`daemon-reload` 後 `systemctl kill -s KILL earlyoom` 再 restart。zeus 用原版 unit（`DynamicUser=true`）正常運作；2026-12-21 查到它是 NIS server，passwd 那行也已含 `nis`，重啟 earlyoom 前先確認不會卡住。
- 驗證：`/proc/$(systemctl show -p MainPID --value earlyoom)/cmdline` 要是 `/usr/bin/earlyoom ...`，journal 有 `mem avail:` 行。
- 2026-11-12 新發現：`user@.service` 對 `systemd-oomd.service` 有 Wants+After。NSS 把 `systemd` 放最後時，oomd 啟動也會卡住（推論同為 sandbox 內查 NIS，未用 strace 確認），每個新 user manager 要等 oomd 90 秒逾時，SSH 登入約 2 分鐘（Athena 實測）。只 `disable` 不夠，因為 Wants 仍會把它拉起來。
- 處理（使用者同意）：athena、mazu、cthulhu、valkyrie 都 `apt-get remove systemd-oomd`（只移除它本身；gnome-settings-daemon、ubuntu-desktop 只是 Recommends），並保留 `systemctl mask systemd-oomd.service systemd-oomd.socket`，防止日後 desktop meta-package 又裝回來。zeus 本來就沒裝這個套件。

- 2026-11-19：utux（有 NIS）在套件同步時新裝了 earlyoom，結果同樣卡在 `(earlyoom)`，而且握著 `/etc/.pwd.lock` 不放，導致其他套件的 `groupadd` 報 `cannot lock /etc/group`（glances postinst exit 82）。用 `lslocks` 可以看到是 `(earlyoom)` 持有鎖。套用同一個 drop-in，並移除＋mask systemd-oomd 後，`dpkg --configure -a` 就恢復正常。往後在 NIS 主機裝 earlyoom，要先放好 drop-in 再安裝。
