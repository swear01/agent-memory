---
title: 接 Dock 有線網路後 SSH 通了，但可能連到另一台
scope: tools/ssh
status: active
updated: 2026-12-28
tags: [ssh, host-key, dock, usb-ethernet, macos]
---

# 接 Dock 有線網路後 SSH 通了，但可能連到另一台

- 連上的可能是另一台已知主機的其他網孔。先用 `system_profiler SPUSBHostDataType` 對照 USB 網卡與 BSD 介面（舊的 `SPUSBDataType` 輸出空白不代表沒認到），再核 carrier、鄰居、hostname、網卡與已知 SSH host key。
- 沒有 DHCP 位址時，可在同一介面做 IPv6 link-local 鄰居探索，保留 scope id。
- 供電燈亮、沒畫面沒網路，不足以判定是否開機或哪個零件壞。
