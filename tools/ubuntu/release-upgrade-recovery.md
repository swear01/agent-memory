---
title: Ubuntu 大版本升級：目錄帳號 SSH 全被拒絕、升級後的 failed units，與沒有 root 時查待更新數量
scope: tools/ubuntu
status: active
updated: 2026-12-28
tags: [ubuntu, release-upgrade, logrotate, sssd, nis]
---

# Ubuntu 大版本升級

一次升一個支援中的版本，不用 `do-release-upgrade -d`。

**用 NIS 等目錄帳號登入的主機群：** 目錄伺服器與用戶端同時升級，套件已換新、還沒重開時，所有目錄帳號的 SSH 都被拒絕，連 `reboot` 都送不進去。先完成並驗證目錄伺服器，再動用戶端（不要把它留到最後）。每台先備好家目錄不在 NFS 的本機管理帳號、一個開著不關的 root session，以及主控台途徑。

重開後：主機把從 NAS 掛來的 home 又 re-export 時，`home.mount` 和 `nfs-server.service` 會互相等待。停掉重複的 re-export。

## 26.04 常見的 failed units

- **`logrotate`：`duplicate log entry for /var/log/cloud-init*.log`。** `cloud-init` 和 `cloud-init-base` 各裝了一份規則。確認內容相同，停用 `cloud-init` 那份。
- **SSSD 一直寫到 `sssd.log.1`。** `/etc/logrotate.d/sssd-common` 的 postrotate 用 `/var/run/sssd.pid`，實際是 `/run/sssd/sssd.pid`，錯誤又被 `|| true` 吞掉。改路徑後送 HUP，確認新 log 有內容。套件更新可能蓋回來。
- **`apport-autoreport` timeout。** 先看 `/var/lib/apport/autoreport` 是否符合你要的回報設定，不要為了消除錯誤就開啟自動上傳。
- **GDM 留下的 `user@` 或 scope 失敗。** 確認目前的登入畫面正常後，清 failed 狀態即可。登入本來就慢時看 [systemd-oomd 與 NIS](../systemd/earlyoom-dynamicuser-nis-hang.md)。

## 沒有 root 時查真正的待更新數量

關掉自動更新的主機，依系統現有清單只看到三十幾個安全更新，實際有一百八十幾個，因為清單是幾週前抓的。先看 `/var/lib/apt/lists` 的時間，再把清單抓到自己的暫存目錄模擬升級，不動系統狀態（指令依 apt 選項寫成，未驗證）：

```bash
D=$(mktemp -d)
mkdir -p "$D/lists/partial" "$D/cache/archives/partial"
apt-get -o Dir::State::lists="$D/lists" -o Dir::Cache="$D/cache" update
apt-get -o Dir::State::lists="$D/lists" -o Dir::Cache="$D/cache" -s dist-upgrade
```

相關：[NVIDIA 驅動升級](../../domains/gpu/nvidia-driver-upgrade-on-ubuntu.md)、[開機卡在 NFS automount](../systemd/nfs-home-automount-boot-hang.md)

私人細節：用 `qmd.sh --private` 搜尋「Ubuntu 升級 failed units snap」。
