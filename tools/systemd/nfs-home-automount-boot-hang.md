---
title: 開機卡死在 NFS automount：ProtectHome 觸發 /home，或 PATH 含 NFS 目錄卡住 snapd.apparmor
scope: tools/systemd
status: active
updated: 2026-12-28
tags: [boot, nfs, automount, protecthome, plymouth, snapd, apparmor, ubuntu]
---

# 開機卡死在 NFS automount

## `/home` 用 `x-systemd.automount`（ProtectHome 提早觸發）

症狀：更新後重開機停在 Plymouth，或網路完全沒有回應，看起來像新核心壞掉。

先查前次開機的 journal。若有下面這行，而且 `systemd-resolved`、`systemd-timesyncd`、`systemd-oomd` 各等了約 90 秒，問題在 `/home` 的 automount：

```text
home.automount: Got automount request for /home, triggered by ... (systemd-oomd)
```

原因：設了 `ProtectHome` 的系統服務在建立 mount namespace 時碰到 `/home`，觸發需要網路的 NFS 掛載；網路又還沒起來，NetworkManager 因此也起不來。

修正：

- fstab 的 `/home` 移除 `x-systemd.automount`，保留 `_netdev,nofail`。其他路徑的 automount 不受影響，可以保留。
- 已經開不了機時，從本機主控台進救援，先讓 `home.automount` 不介入這次開機，再改 fstab。

檢查：重開後用 `findmnt -t nfs4 /home` 確認掛載、讀一個代表檔案、看 `systemctl --failed`。設了 linger 的使用者服務若沒回來，查 `user@<uid>.service` 與帳號來源（SSSD／NIS）是否比它晚就緒。

## `snapd.apparmor.service` 一直 Starting，開機不往下走

原因：`/etc/environment` 的 PATH 含有 NFS automount 底下的目錄。早期服務找執行檔時觸發掛載，NFS 等 network-online，網路又排在 sysinit 之後，而 snapd.apparmor 在 sysinit 之前，形成等待環。

- 早期服務的 PATH 只留本機目錄。NFS 上的共用工具改由 `/etc/profile.d/` 在登入時加入；非登入的 SSH 指令要自己 source。

## 本機管理帳號

- 整個 `/home` 掛 NFS 後會蓋住本機帳號的家目錄與 `authorized_keys`。救援／管理帳號的家放 `/local-home/<user>`。

換掉使用中的 `/home` 掛載見 [免重開機切換](nfs-version-switch-without-reboot.md)。

私人細節：用 `qmd.sh --private` 搜尋「NFS home automount 開機」、「GPU 主機 驅動 CUDA 維護」。
