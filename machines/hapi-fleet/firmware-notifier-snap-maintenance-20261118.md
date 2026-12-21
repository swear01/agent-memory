---
title: firmware-notifier 重啟迴圈與 snap／apt 分批維護
scope: machines/hapi-fleet
project: hapi
status: active
confidence: high
created: 2026-11-19
updated: 2026-12-22
tags:
  - snap
  - firmware-updater
  - systemd
  - apt
  - reboot
---

# Snap firmware-notifier crash loop 與分批維護

## firmware-notifier 重啟迴圈

- Headless SSH／VS Code session 沒有 `org.freedesktop.Notifications`，firmware-notifier 會出現 `DBus.Error.ServiceUnknown`、exit 255，然後不斷重啟。
- Rev 262 在有桌面的 utux 可用，但在 headless Cthulhu 仍會 crash。
- 停用方式：執行 `systemctl --global disable snap.firmware-updater.firmware-notifier.timer`，並停止目前登入者的 user timer/service。改 firmware 本體與停 notifier 是兩件事。
- 已處理 Cthulhu、Valkyrie、Athena 與 utux；utux 另有使用者層 mask。Mazu、Zeus 當時未裝此 snap。
- `snap stop --disable --users=all` 在多使用者主機可能等 user agent timeout。
- Snap refresh 後，重新查 `/etc/systemd/user/timers.target.wants/` 和 active user units。
- 主機 admin principal 須從 live SSH/sudo 檢查。避免把 utux 的 NIS admin 群組誤當成已配置同一把登入 key 或 NFS home。

## Snap／apt 更新

- 手動升級前先備份 config，並安排 needrestart 行為。依 Ubuntu phasing，保留當下未輪到的更新。
- Snap Store API 偶發拒絕或 timeout 時，查外部對照、change log 與 rollback，並延遲重試。`snap download` 同樣依賴 Store API。
- 不要把單一網站仍能連通當成 API 已恢復。

## 其他主機注意事項

- Zeus 是唯一 NIS master。重開前安排本機救援，逐機核對 SSH/NSS。舊的「stop ypbind」測試不代表黑洞情境。
- NSS/PAM／DROP 驗收見 [NIS 復原](ubuntu-upgrade-recovery-runbook.md#2026-11-19-部署與-drop-驗收)。
- NVIDIA 595 driver 安裝被重開截斷時，見 [NVIDIA 595 driver postinst 收尾](nvidia-595-driver-postinst-recovery.md)。
