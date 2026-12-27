---
title: "FortiGate SSL VPN：沒有 sudo 時用 openconnect + ocproxy，與同一台 Mac 並行兩條 openfortivpn"
scope: tools/network
status: active
updated: 2026-12-28
tags: [FortiGate, openconnect, ocproxy, openfortivpn, ppp, route]
---

# FortiGate SSL VPN：沒有 sudo，與並行兩條連線

## 沒有 sudo：`openconnect --protocol=fortinet --script-tun` + ocproxy

- 沒 root 時 `apt-get download` 後 `dpkg -x` 解到自己的目錄，用 `LD_LIBRARY_PATH` 補依賴（Ubuntu 26.04）：libopenconnect5、libstoken1t64、libpskc0t64、libtomcrypt1、libtommath1、libxmlsec1-1、libxmlsec1-openssl1、ocproxy、vpnc-scripts。
- FortiGate 可能不允許 reconnect-after-drop，並有 idle／session 時限；斷線後 openconnect 會直接退出，靠 `systemctl --user` 服務（`Restart=always`、`RestartSec=60`，需 linger）重啟重登。
- 多台主機共用 home 時，只在一台跑這個服務，共用的 `~/.ssh/config` 加一個目標 Host：跑服務的那台用 `nc 127.0.0.1 <local-port>`，其他主機用 `ssh -W` 經過那台。

## 同一台 Mac 並行兩條 openfortivpn

- helper 若依可執行檔路徑找行程，兩條連線會互相認錯。第二條要用獨立路徑的 `openfortivpn` 複本、獨立 PID 檔與路由；只導目標主機的 `/32`，不改預設路由或 DNS。
- 兩條共用的 OpenSSL 更新或重裝時，要一起檢查。

私人細節：用 `qmd.sh --private` 搜尋「openconnect」、「兩條 openfortivpn」。
