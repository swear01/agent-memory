---
title: Podman 大量短指令很慢、暫停失敗與 cgroup v1 的坑
scope: tools/podman
status: active
updated: 2026-12-28
tags: [podman, runc, conmon, cgroup-v1, tmpfs, hdd, freezer]
---

# Podman 大量短指令很慢、暫停失敗

環境：Rocky 8、Podman 4.9.4（rootful）、cgroup v1、系統碟是傳統硬碟，同時有 20–40 個容器不斷 `exec`。

## CPU 很閒，但每個 exec 要等好幾秒

- 光列出容器就花 28 秒。Podman 每個小動作都寫狀態檔，全擠在硬碟上，不是核心不夠。
- 把 `--root`、`--runroot` 和暫存目錄放到 tmpfs，映像的封存檔留在磁碟（重開機會清空，要能重新載入）。20 個容器同時操作：116.6 秒變 2.8 秒，單一指令中位數 6.7 秒變 0.11 秒。

## 其他坑

- **慢被誤判成故障。** 回應慢或 exec 紀錄遺失不等於容器死了，先重查狀態；曾因此誤停健康的工作。
- **暫停失敗。** `runc` 暫停忙碌的容器時可能太早放棄。改成自己直接凍結，並等到狀態真的停住。
- **程序累積。** 每次 exec 後 `conmon` 會留約 5 分鐘。
- **主機名單外洩。** Podman 預設把主機的 `/etc/hosts` 帶進容器，斷網的容器也看得到內部主機名和位址。在設定關掉，並放進隔離測試。
- **優先權沒生效。** 透過 systemd 啟動時設的 nice 曾被忽略，用 `ps -o ni` 核對。
- **CPU 秒量不準。** 沒有 cgroup 而只輪詢 `/proc`，會漏掉短命子程序（實測 1.8 秒只記到 0.07）；父程序累計的子程序時間在程式忽略 `SIGCHLD` 時是 0。要按 CPU 秒限額就用 cgroup 計量。
