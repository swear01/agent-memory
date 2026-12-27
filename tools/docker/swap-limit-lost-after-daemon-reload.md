---
title: systemctl daemon-reload 讓執行中的 Docker 容器失去禁用 swap 的設定
scope: tools/docker
status: active
updated: 2026-12-28
tags: [docker, systemd, cgroup, runc, swap, memory]
---

# daemon-reload 後，容器又能用 swap

**症狀：** 容器用 `--memory=X --memory-swap=X` 啟動（不准用 swap），主機跑過 `systemctl daemon-reload` 後，`memory.swap.max` 從 `0` 變成 `max`。任何人在同一台做全機重載都會觸發，包括套件升級和 snap 自動更新。

**原因：** runc 直接寫了 cgroup，但 systemd 的 scope 仍記著 `MemorySwapMax=infinity`，重載時把它寫回去。見 [opencontainers/cgroups #74](https://github.com/opencontainers/cgroups/issues/74) 和[修正 #78](https://github.com/opencontainers/cgroups/pull/78)。runc 1.5.3 內含的 opencontainers/cgroups v0.1.0 仍受影響，containerd.io 2.4.3 附的也相同。

## 重載前先查

對 `docker inspect` 裡 `HostConfig.MemorySwap == HostConfig.Memory > 0` 的執行中容器，用完整 ID 比對：

```bash
cat /sys/fs/cgroup/system.slice/docker-<ID>.scope/memory.swap.max
systemctl show docker-<ID>.scope -p MemorySwapMax
```

- 前者 `0`、後者 `infinity`：現在正常，重載就會壞。等工作結束再重載。
- 前者已是 `max`：限制已經失效。若這批結果要求不用 swap，記下異常；事後改回 `0` 不能證明整段都符合。

## 套件升級時跳過重載

有些套件的 postinst 會自己跑 `systemctl daemon-reload`（例如 `nvidia-container-toolkit-base`）。先用 `apt-get download` 加 `dpkg-deb -e` 查安裝腳本。只要不需要立刻啟用新的 unit，可以讓 systemctl 略過：

```bash
sudo env SYSTEMD_OFFLINE=1 DEBIAN_FRONTEND=noninteractive apt-get install --only-upgrade --no-remove <套件>
```

這也會略過該套件對服務的啟動和停止，所以不要用在需要重啟服務的升級。**檢查：** `journalctl _PID=1 --since <開始時間> | grep -i reload` 沒有輸出，且容器的 `memory.swap.max` 前後相同。

**副作用：** 服務仍跑舊版。snapd 會因用戶端與 daemon 版本不同，每次執行 snap 指令都重做 `Regenerate security profiles`（`snap changes` 大量重複，`snap version` 兩行版本不同）。`systemctl restart snapd` 即可停止。已在一台 unit 已是最新的主機確認重啟不會觸發重載。

## snap 自動更新

`snap refresh` 會由 snapd.service 觸發 daemon-reload，自動更新也一樣。用 `snap refresh --time` 看下一次時間，`snap refresh --list` 看有沒有待更新項目。沒有 annotation 又不能中斷的實驗開始前，由管理者決定是否用 `sudo snap refresh --hold=72h` 暫停，到期會自動恢復。

## 做法

啟動時加上 annotation，讓 systemd 也知道這個限制：

```bash
docker run --memory=64m --memory-swap=64m \
  --annotation 'org.systemd.property.MemorySwapMax=uint64 0' ...
```

這樣兩層讀回都是 `0`。實測 snap 更新在工作執行中觸發多次重載，帶此 annotation 的容器 `memory.swap.max` 仍為 `0`，所以有 annotation 就不必避開重載。先用 `docker inspect -f '{{json .HostConfig.Annotations}}' <容器>` 確認。

**檢查：** 換 runc 或 containerd 版本後，用臨時容器重讀上面兩個值。版本號變新不代表內含的函式庫已修正。

相關：[限制每個登入帳號的記憶體](../systemd/user-slice-memory-limits.md)

私人細節：私人庫 `machines/hapi-fleet/user-slice-memory-limit.md`
