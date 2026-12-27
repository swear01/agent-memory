---
title: "tailnet 架服務的坑：授權 URL 過期仍顯示 Login successful、映像沒有 cron、首次 TLS 很慢"
scope: tools/network
status: active
updated: 2026-12-28
---

- `tailscale up` 授權 URL 過期時 tailscaled log 出現 `http 410: auth path not found`，瀏覽器仍顯示 Login successful，要重新產生 URL。
- Caddy 向 tailscaled 取憑證時，第一次 TLS handshake 可能超過 10 秒，curl 要給長 timeout。
- OCI Ubuntu 映像自帶 `netfilter-persistent` 的 iptables（INPUT 最後 REJECT），不要再裝 ufw；Tailscale 自己加 `ts-input` 放行 `tailscale0`。容器用 `network_mode: host` 並只綁 `127.0.0.1`，避免 Docker NAT 規則混進這份 iptables。
- 映像可能沒裝 cron，`/etc/cron.d` 的檔案不執行也不報錯。先確認，或用 systemd timer。
