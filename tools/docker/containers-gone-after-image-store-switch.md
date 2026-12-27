---
title: Docker 升級重開後容器與映像全部消失：image store 切換
scope: tools/docker
status: active
updated: 2026-12-28
tags: [docker, containerd-snapshotter, overlay2, restart-policy, systemd]
---

# Docker 升級重開後容器與映像全部消失

- **症狀：** 系統升級並重開後，`docker ps -a` 和 `docker images` 都是 0，反向代理回 502。比對升級前後的 dockerd 日誌：storage driver 從 `overlay2` 變成 `overlayfs`、`containerd-snapshotter=true`，就是換了 image store。[官方說明](https://docs.docker.com/engine/storage/containerd/)
- 官方說舊資料通常仍在磁碟上，但先確認 `/var/lib/docker/overlay2` 還在，再決定要不要切回去。實例中該目錄已不存在，原因沒查出來。
- **修法：** 備份設定與資料庫後，用 compose 重建。再加一個開機執行 `docker compose up -d` 的 systemd unit（只驗到 unit 能啟動服務，沒有再重開整台測試）。
