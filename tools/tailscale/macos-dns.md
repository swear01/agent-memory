---
title: macOS 的 Tailscale：DNS 解析全滅與版本半升級、開機後沒連上
scope: tools/tailscale
status: active
updated: 2026-12-28
tags:
  - tailscale
  - dns
  - macos
---

# macOS 的 Tailscale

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
