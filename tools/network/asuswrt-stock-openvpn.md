---
title: "原廠 ASUSWRT 388 的 OpenVPN 與自動化登入"
scope: tools/network
status: active
updated: 2026-12-28
---

# 原廠 ASUSWRT 388 的 OpenVPN 與自動化登入

- **空帳密的 `login.cgi` 也算登入失敗**（例如 credential pipe 被 `</dev/null` 取代）。兩次後回 `error_status=10`、`captcha_on=1`，腳本登入會一直失敗。web token 綁 User-Agent。
- 送表單要帶所選的 VPN server unit，否則 unit 設定沒套用，可能出現 `server-bridge` 錯誤。
- 沒有純憑證模式；`vpn_server1_igncrt=1` 是「只用帳密」。router 的管理帳號也是隱含的 OpenVPN 使用者。
- 原廠韌體不跑 `/jffs/scripts`；開機掛勾只有 `script_usbmount` 等，插著 USB 才觸發。
- 改 OpenVPN 使用者密碼：送 `action_mode=apply`、`vpn_server_unit=1`、`vpn_serverx_clientlist=<清單>`、`rc_service=restart_chpass;`，不必重啟 OpenVPN，已連線的人也不會斷。讀回時密碼會被遮蔽，重送清單要備齊每個人的密碼。
- **連上 VPN 卻到不了 LAN（router 不是 LAN 的 gateway 時）。** `service restart_firewall` 後，原廠 388 會自己建好 tun 的 FORWARD 放行；還缺的是 SNAT：`iptables -t nat -A POSTROUTING -s <VPN 位址池> -d <LAN 網段> -o br0 -j SNAT --to <router 的 LAN IP>`。用外部連線實測一個 LAN 服務。
- 從 LAN 內的機器測試時，推送的 LAN 路由會把隧道自己的封包也吸進去，看起來像 LAN 不通。先加 `ip route add <VPN server>/32 via <原本的 gateway>`。

私人細節：用 `qmd.sh --private` 搜尋「OpenVPN」。
