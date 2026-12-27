---
title: cloudflared tunnel：公開網址回 530（自動更新後退出）或 404（請求沒到目標 tunnel），以及新增 TXT
scope: tools/cloudflared
status: active
updated: 2026-12-28
tags: [cloudflared, tunnel, autoupdate, ingress, dns, txt]
---

# cloudflared：公開網址回 530 或 404

## 530：自動更新後 tunnel 消失

- 用 `nohup` 之類手動啟動時，cloudflared 自動更新後會自己退出，沒有人把它拉回來。log 依序出現 `cloudflared has been updated to version ...`、`Initiating shutdown`、`Tunnel server stopped`。
- 交給 systemd `Restart=always`，保留自動更新。`--no-autoupdate` 只是避開症狀。沒有 root 時用 `systemctl --user`，並 `loginctl enable-linger <user>`，否則重開機後沒登入可能不會啟動。
- 剛重啟的第一次檢查可能仍是 530。
- 執行檔放在 NFS home 上時，NFS 一卡住，新啟動的 cloudflared 也會停在 D state。執行檔、設定和憑證都放本機磁碟。

## 404：多條 named tunnel，目標 connector 沒收到請求

- 比較請求前後目標 connector 的 `cloudflared_tunnel_total_requests`。完全沒增加，就是請求沒到這條 tunnel，不要先放寬 ingress。
- `cloudflared tunnel info <name>` 曾顯示預設設定檔裡的另一條 tunnel。一律加 `--config "$CFG"` 並用 UUID，`route dns` 也一樣，再核對回報的 tunnelID。既有 DNS 記錄指向其他服務時，先確認歸屬與授權，不要預設加覆寫旗標。路由更新可能延遲。

## 新增 TXT 記錄

`cloudflared` 只能替 tunnel 建 hostname 路由，不能新增 TXT（例如網域驗證）。改用 Cloudflare API、網頁，或官方預覽版 CLI `cf`（`npm install -g cf`，v0.0.6 實測可新增）。
