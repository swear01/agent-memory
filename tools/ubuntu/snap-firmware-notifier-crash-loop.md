---
title: 無桌面的 Ubuntu 上 snap firmware-notifier 不斷重啟
scope: tools/ubuntu
status: active
updated: 2026-12-28
tags: [snap, firmware-updater, systemd, dbus]
---

# snap firmware-notifier 不斷重啟

**症狀：** 只用 SSH 或 VS Code Remote 登入的 Ubuntu 主機，`snap.firmware-updater.firmware-notifier` 一直重啟，log 有 `DBus.Error.ServiceUnknown`、exit 255。

**原因：** 這個 session 沒有 `org.freedesktop.Notifications`。有桌面的主機用同一版（rev 262）正常。

**做法：**

- `systemctl --global disable snap.firmware-updater.firmware-notifier.timer`，再停掉目前登入者的 user timer 和 service。這只停通知，不影響韌體更新本身。
- 多使用者主機上，`snap stop --disable --users=all` 可能一直等 user agent 直到逾時。

**檢查：** 每次 snap refresh 後，重查 `/etc/systemd/user/timers.target.wants/` 和仍在跑的 user unit，設定可能被改回來。

- Snap Store API 偶爾拒絕或逾時，`snap download` 也走同一個 API。網站打得開不代表 API 已恢復，過一陣子再試。

私人細節：用 `qmd.sh --private` 搜尋「Ubuntu 升級 failed units snap」。
