---
title: 重載 systemd 會讓執行中 Docker 容器失去禁用 swap 的設定
scope: machines/hapi-fleet
tags: [docker, systemd, cgroup, runc, swap, memory, athena, valkyrie, mazu]
status: active
created: 2026-12-21
updated: 2026-12-22
---

# 有 Docker 作業時先查 swap 再重載 systemd

2026-12-21 在 athena、valkyrie、mazu 套用登入帳號 RAM 上限時，全機 `systemctl daemon-reload` 使正在跑的 Docker 容器失去禁用 swap 的設定。容器在 system.slice，觸發點是全機重載。相關上游 issue 與修正見 [opencontainers/cgroups #74](https://github.com/opencontainers/cgroups/issues/74) 和 [修正 #78](https://github.com/opencontainers/cgroups/pull/78)。

## 重載前的檢查

- 重載或升級套件前，對 `docker inspect` 中 `HostConfig.MemorySwap == HostConfig.Memory > 0` 的執行中容器，用完整 ID 比對 `/sys/fs/cgroup/system.slice/docker-<ID>.scope/memory.swap.max` 和 `systemctl show docker-<ID>.scope -p MemorySwapMax`。
- 若前者 0、後者 infinity，等作業結束再重載。
- 若前者已是 max，保留異常紀錄，後來改回 0 無法證明整段執行符合限制。

## runc 與 containerd 版本

- 三台的 runc 1.5.3 內含 opencontainers/cgroups v0.1.0。Mazu 檢查候選 containerd.io 2.4.3 仍相同。
- 換版後要查內含依賴，並用臨時容器驗證兩層都是 0。

## Mazu 的臨時容器驗證與 annotation 解法

- Mazu 的臨時容器實測 `--memory=64m --memory-swap=64m` 仍有落差。
- 加上 `--annotation 'org.systemd.property.MemorySwapMax=uint64 0'` 後，兩層與 transient scope 檔都為 0。
- 未在作業中重載測試，不要為單一作業修改全機 Docker 預設。

相關：[[user-slice-memory-limit]]、[[earlyoom-nis-dynamicuser]]
