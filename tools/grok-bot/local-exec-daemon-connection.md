---
title: Grok Bot.app 無法連線本機電腦的排查
scope: tools/grok-bot
status: active
created: 2026-10-09
updated: 2026-12-22
tags: [grok-bot, local-exec-daemon, dns, tailscale]
---

# Grok Bot.app 無法連線本機電腦的排查

症狀：`Grok Bot.app` 顯示無法連線本機電腦。

1. 檢查 `~/.grokbot/local-exec-daemon.log` 是否出現 `ConnectError (ENOTFOUND)` 或 `watch_outage`。
2. 若公網 DNS（`1.1.1.1`）正常而本機失敗，先執行 `sudo dscacheutil -flushcache; sudo killall -HUP mDNSResponder` 清快取，並檢查 Tailscale DNS（`100.100.100.100`）。
3. 若為上游 gateway 波動，daemon 會在連線恢復後自動記錄 `outcome: "reconnected"`。
