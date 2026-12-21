---
title: Colima 虛擬機 CPU 高：分層診斷，包含 guest systemd-logind 案例
scope: tools/colima
tool: Colima
status: active
confidence: high
evidence: >-
  Host Virtualization VM stayed near 100% CPU while Docker used 0%; guest
  systemd-logind used 99.7%, D-Bus queues were full, and SIGKILL plus respawn
  reduced host VM CPU to about 1.5%; root trigger remains unknown.
created: 2026-08-18
updated: 2026-12-22
tags:
  - colima
  - lima
  - virtualization
  - docker
  - systemd-logind
  - dbus
  - cpu
  - diagnostics
---

# Procedure

The visible macOS Virtualization.framework process is only the VM wrapper. Attribute CPU in layers:

1. Use host process/file inspection to confirm the VM belongs to Colima.
2. Check `colima status` and sample guest processes through `colima ssh`.
3. Check `docker stats` and `docker top` before blaming a container.
4. Inspect guest systemd/D-Bus health when container CPU is low.

A standalone `limactl list` result may not be authoritative while Colima is managing the VM; compare it with `colima status` and guest evidence.

# Case: guest systemd-logind 佔滿 CPU

- 現象：host 的 VM 程序接近 100% CPU，Docker 容器 CPU 為 0.00%。guest 的 `systemd-logind` 為 99.7%，`loginctl` 與 D-Bus 回報 queue 已滿及 time-out。
- 重啟服務與 SIGTERM 都無法恢復。對卡住的 guest process 送 SIGKILL 後 systemd 會重新拉起，host VM CPU 降到約 1.5%，Docker 仍在運行。
- 這只是即時的恢復做法，不是根因。根因未知，待復發時再查，在此之前不要宣告已解決。
