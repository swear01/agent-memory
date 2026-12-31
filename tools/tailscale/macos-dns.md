---
title: macOS 的 Tailscale：DNS 解析全滅與版本半升級、VPN On Demand 與 tsnet
scope: tools/tailscale
status: active
updated: 2027-01-01
tags:
  - tailscale
  - dns
  - macos
  - tsnet
---

# macOS 的 Tailscale

## 只讓單一 HTTPS 服務走 tailnet，系統 VPN 平常關閉

先分清「登入時開 App」「系統 VPN 自動連線」和「獨立 tsnet 節點」。用 `scutil --nc show Tailscale` 查看 OnDemandEnabled 和規則，用 `scutil --nc status Tailscale` 看實際狀態。Wi-Fi / Ethernet 設 Always 時，日誌中的一般 App 可能只是觸發流量來源。Detect MagicDNS hostnames 比對的是 *.ts.net，不是特定 App；實測原生請求可能首次失敗、重試才成功，Chromium 擴充功能也未必喚醒 VPN。若要手動連線，關閉該偵測與 VPN On Demand；App 顯示斷線而系統仍連線時，先排除使用中的連線，再退出 App 複查。不要單憑殘留規則判定已啟用。

- 用獨立 [tsnet](https://pkg.go.dev/tailscale.com/tsnet) 節點，單次授權、持久化私有狀態、專用 tag，只授予目標 IP 的 TCP 443，檢查其他 grants 並加入拒絕測試。固定目的地，不提供任意代理或直連備援。雙向轉送 TLS，不終止或略過驗證。
- 先在非特權埠以 `curl --noproxy '*' --connect-to "$host:443:127.0.0.1:18443" "https://$host/alive"` 測試（健康路徑依服務調整）。再讓 launchd 只綁 IPv4 回環 443，以非 root 使用者接收 launch_activate_socket，檢查監聽位址。先用 --resolve 測試，通過後才加單一 hosts 映射。任何本機程式都能連該入口，同名的其他埠也會指到本機。
- 驗收要看實際客戶端的同步時間、伺服器回應、VPN 前後仍斷線，不能只看離線快取。代理可常駐，不表示系統 VPN 開啟。還原先移除專屬 hosts 行並刷新快取，再停服務；還原解析失敗時保留代理。另見 [VPN On Demand](https://tailscale.com/docs/features/client/ios-vpn-on-demand)。

## DNS 異常與 Tailscale 半升級（2026-10-28）
- 症狀：DNS 解析失敗（網路通但網頁打不開）。系統 log 已被清掉，根因無法證實。
- 嫌疑：Tailscale「Use Tailscale DNS」開啟，所有查詢先走 100.100.100.100 再轉 1.1.1.1；轉發卡住就全滅。
- 發現：App 1.104.2，但 network extension 仍是 1.102.4（`systemextensionsctl list | grep -i tailscale`，CLI 也會警告 version mismatch）。
- 修法：`osascript -e 'quit app "Tailscale"'; open -a Tailscale`，extension 自動換成新版，舊版標記 reboot 時移除。
- 驗證：`dscacheutil -q host -a name google.com` 與 `... <host>.<tailnet>.ts.net` 都要能解析。
- 禁止：不要用 `tailscale set --accept-dns=false`，這樣會失去 .ts.net 名稱解析。
- 下次再發生：當下立刻抓 `scutil --dns`、`tailscale dns status`、`log show --last 10m --predicate 'process=="mDNSResponder"'`。

## 開機後沒連上：主程式沒啟動

- 症狀：開機後 tailnet 不通，只有 network extension 在背景，Tailscale 主程式沒在跑。`TailscaleStartOnLogin` 為 0，登入項目也沒有 Tailscale。
- 做法：
  1. `osascript -e 'tell application "System Events" to make login item at end with properties {path:"/Applications/Tailscale.app", hidden:true}'`
  2. `defaults write io.tailscale.ipn.macsys TailscaleStartOnLogin -bool true`
  3. `open -g -j -a Tailscale`，再 `tailscale up`。
- 重開機後會自動連上這點尚未實測。

私人細節：用 qmd.sh --private 搜尋「Tailscale 開機自啟動」
