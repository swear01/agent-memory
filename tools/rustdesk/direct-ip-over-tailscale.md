---
title: "RustDesk relay 逾時時改用 Tailscale 直連 IP（Windows）"
scope: tools/rustdesk
status: active
updated: 2026-12-27
---

# RustDesk relay 逾時時改用 Tailscale 直連 IP（Windows）

- 症狀：`Failed to create relay connection ... deadline has elapsed`。
- Windows 服務以 LocalService 執行，設定在 `C:\Windows\ServiceProfiles\LocalService\AppData\Roaming\RustDesk\config\RustDesk2.toml`，log 在 `...\RustDesk\log\server`。
- 修法：`[options]` 加 `direct-server = 'Y'`（先備份），重啟服務，監聽 TCP 21118。防火牆只允許 `100.64.0.0/10` 連 21118、擋其他來源，再用 Tailscale IP 連線。
