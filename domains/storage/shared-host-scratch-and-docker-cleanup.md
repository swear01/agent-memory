---
title: 多人 Linux 主機的根磁碟滿了：/var/tmp 暫存與 Docker 的清理邊界
scope: domains/storage
status: active
updated: 2026-12-28
tags: [disk, var-tmp, docker, containerd, cleanup]
---

# 多人 Linux 主機的根磁碟滿了

## 清 /var/tmp

- 候選條件：整棵樹 7 天內沒有寫入（取最深 4 層的最新 mtime），而且沒有活著的程序引用。
- 請人同意前，先在筆記和設定裡搜尋每個路徑，標出有人要求保留的。
- 保留服務的狀態目錄、`systemd-*`、點開頭的目錄和本機資料庫。
- 遇到別人或 root 擁有的檔案出現 `Permission denied`，回報殘留大小，不要自行加 sudo 或改權限。
- 升級前自動產生的資料庫備份常沒有保留期限。新版驗證後（SQLite 跑 `quick_check`）只留最新一份，連同它的 `-shm`、`-wal`。服務使用中不要直接 `VACUUM`。

## 清 Docker

- `docker info` 的 Driver 是 `overlayfs` 時，內容可能在 `/var/lib/containerd`。不要和 `/var/lib/docker` 重複相加。
- 可先做：`docker container prune -f`（停止的容器，可寫層可能很大）、`docker builder prune -af`、`docker image prune -f`（只刪 dangling）。先確認停止的容器裡沒有別人要留的資料。
- 有 tag 但未使用的 image，確認沒有停止的容器引用且能重建再刪；不要直接 `docker image prune -a`，也不要手刪 `overlay2` 或 volume。
- Build cache 和 image 可能共用 blob，`df` 下降的量會比 `docker system df` 顯示的少。

私人細節：用 `qmd.sh --private` 搜尋「磁碟 暫存 清理」。
