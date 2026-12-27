---
title: Colima 虛擬機 CPU 接近 100%、容器卻是 0%：guest systemd-logind 案例
scope: tools/colima
status: active
updated: 2026-12-28
tags: [colima, lima, virtualization, docker, systemd-logind, dbus, cpu]
---

- 確認 VM 屬於 Colima 時，`limactl list` 的結果可能不準，要和 `colima status` 對照。
- 現象：host 的 VM 程序接近 100% CPU，容器是 0.00%。guest 的 `systemd-logind` 為 99.7%，`loginctl` 與 D-Bus 回報 queue 已滿及 time-out。
- 重啟服務與 SIGTERM 都無法恢復。對它送 SIGKILL 後 systemd 會重新拉起，host 的 CPU 降到約 1.5%，Docker 仍在運行，不必重啟 Colima。
- 這只是當下的恢復做法，根因未知。
