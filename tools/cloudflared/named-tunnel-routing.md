---
title: cloudflared 多條 named tunnel 時，公開網址回 404 但目標 connector 沒收到請求
scope: tools/cloudflared
status: verified
updated: 2026-12-25
---

本機 origin 正常、`ingress rule` 匹配、connector 顯示 `Registered tunnel connection`，但公開 HTTPS 回 404，先比較請求前後目標 connector 的 `cloudflared_tunnel_total_requests`。若完全沒增加，不要先放寬 ingress。DNS 能解析到 Cloudflare IP 不表示指向正確的 tunnel。

同一帳號管理多條 tunnel 時，曾見 `cloudflared tunnel info <name>` 顯示的是預設設定檔裡的另一條 tunnel。不要單靠位置參數的名稱判斷。先核對專用設定檔的 tunnel UUID、服務啟動日誌的 tunnelID 和以下輸出一致：

```sh
cloudflared tunnel --config "$CFG" info "$UUID"
cloudflared tunnel --config "$CFG" ingress validate
cloudflared tunnel --config "$CFG" ingress rule "https://$HOST/health"
```

建立已獲授權的新 DNS 路由時同樣指定 `cloudflared tunnel --config "$CFG" route dns "$UUID" "$HOST"`，核對回報的 tunnelID。不要預設使用覆寫旗標。若既有記錄錯指其他服務，先確認歸屬與變更授權。路由更新可能有傳播延遲；以外部 HTTPS 實測、目標 connector 計數或 origin 日誌交叉確認，再驗證受保護路徑拒絕未授權請求。
