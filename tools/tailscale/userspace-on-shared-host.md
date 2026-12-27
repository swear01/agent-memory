---
title: 共用 Linux 主機上的 userspace Tailscale：ProxyCommand 的 socket 路徑無效，以及 policy 收窄
scope: tools/tailscale
tool: tailscale
status: active
updated: 2026-12-28
tags: [tailscale, userspace-networking, systemd-user, ssh, ProxyCommand, tag, grants]
---

- 用 `systemctl --user` 服務跑 userspace 模式的 `tailscaled`，不要跑系統層的：後者會建網卡和路由，主機上每個帳號都能連進 tailnet。home 是 NFS 共用時加 `ConditionHost=<主機>`，否則別台也會啟動同一個節點。
- `~/.ssh/config` 寫 `ProxyCommand tailscale --socket=/run/user/<uid>/<名稱>/tailscaled.sock nc %h %p`。ssh 不展開 systemd 的 `%t`，`%i` 在 ProxyCommand 也無效，uid 要寫死。
- 權限用標籤收窄：在 policy 加 `tagOwners`，再加一條 grant，只准該標籤連到目標機的 `tcp:22`，並在 `tests` 寫好 accept 和 deny。只新增，不要貼整份範本：`autogroup:member` 全開的那種會蓋掉既有對其他成員的限制。
- 改 policy 沒有 CLI，要用網頁後台或 API 金鑰。
