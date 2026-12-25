---
title: 在多人共用的 Linux 主機上，只替自己的帳號接上 Tailscale
scope: tools/tailscale
tool: tailscale
status: active
updated: 2026-12-26
tags: [tailscale, userspace-networking, systemd-user, ssh, ProxyCommand, tag, grants]
---

共用主機不要跑系統層的 `tailscaled`：它會建網卡和路由，主機上每個帳號都能連進 tailnet。改用使用者服務加 userspace 模式。

- `systemctl --user` 服務執行 `tailscaled --tun=userspace-networking --statedir=<私有目錄> --socket=%t/<名稱>/tailscaled.sock --port=0`，`RuntimeDirectoryMode=0700`。home 是 NFS 共用時加 `ConditionHost=<主機>`，否則別台也會啟動同一個節點。登出後要繼續跑，需要 linger。
- 每個 `tailscale` 指令都要帶 `--socket=`。登入時加 `--shields-up`，不收連入連線。
- userspace 模式沒有路由，直接 `ssh <tailnet 位址>` 不會通。在 `~/.ssh/config` 用 `ProxyCommand tailscale --socket=/run/user/<uid>/<名稱>/tailscaled.sock nc %h %p`。ssh 不展開 systemd 的 `%t`，`%i` 在 ProxyCommand 也無效，uid 要寫死。
- 服務剛啟動時 socket 還沒出現，太早查會誤判成失敗；先看 `systemctl --user is-active`。

權限用標籤收窄：在 policy 加 `tagOwners`，再加一條 grant，只准該標籤連到目標機的 `tcp:22`，並在 `tests` 寫好 accept 和 deny。只新增，不要貼整份範本：`autogroup:member` 全開的那種會蓋掉使用者對其他成員的限制。改 policy 沒有 CLI，要用網頁後台或 API 金鑰。

驗證：目標的 22 埠連得上，其他埠和其他機器連不上，`tailscale status` 只列出允許的機器。
