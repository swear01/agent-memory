---
title: "Apache Guacamole 遠端桌面：statusCode 797、VPN 時通時斷與終端不吃按鍵"
scope: tools/browser
status: active
updated: 2026-12-28
tags: [guacamole, 797, TUNNEL_ERROR, xrdp, remote-desktop]
---

# Apache Guacamole 遠端桌面：statusCode 797、VPN 時通時斷與終端不吃按鍵

- **VPN 或網路已通，仍回 `TUNNEL_ERROR`／`statusCode 797`。** 先懷疑連線數上限，也就是舊連線還佔著。回到仍保有原 session 的 Guacamole 分頁正常登出，再重新登入，以 `CONNECTED` 加上實際桌面畫面驗證。只刷新頁面、重拿 token 或等一下不等於登出。原 session 已經遺失時，登出新 session 不保證會釋放舊連線。
- **不登出也能清掉自己殘留的連線（未驗證，只查過 1.5.5 和 1.6.0 原始碼）。** JDBC 驗證擴充讓一般使用者 DELETE 自己的連線。從 `localStorage` 的 `GUAC_AUTH` 取 token（不要印出），`GET api/session/data/<dataSource>/activeConnections` 列出後，只對舊的那一筆 DELETE。用 LDAP 登入時 `<dataSource>` 可能是 `mysql` 或 `postgresql`，和 `auth.dataSource` 不同。
- **VPN 顯示已連線，網頁卻時通時斷（curl 回 `000`）。** 先看本機負載。10 核心的 load 超過 100 時，使用者空間的 VPN 程式（openfortivpn）搶不到 CPU，斷了三個多小時，重連 VPN 沒用。降低本機工作的優先級和數量後就穩定。
- **連線指向 balancing group 時，不能指定機器。** 重新登入可能換一台。開工前核對 `hostname`，不要假設之前的背景程序在這台。不要把群組的總連線數當成自己佔用的。
- **滑鼠能用，但某個終端機完全不吃按鍵。** 直接開一個新的終端機視窗。
- Guacamole 的檔案裝置會掛成 FUSE（例如 `~/thinclient_drives`）。清理家目錄時不可 `rm`，`du` 要加 `-x`。

用腳本自動操作與上傳檔案見 [Guacamole 自動化](guacamole-cdp-automation.md)。

私人細節：用 qmd.sh --private 搜尋「Guacamole 797」
