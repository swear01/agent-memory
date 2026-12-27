---
title: Grok Bot（Mac App）：無法連線本機電腦，與關窗後仍留在 Dock
scope: tools/grok-bot
status: active
updated: 2026-12-28
tags: [grok-bot, macOS, local-exec-daemon, dns, tailscale, dock, quick-chat, menu-bar]
---

# Grok Bot Mac App 的問題

## 顯示無法連線本機電腦

1. 檢查 `~/.grokbot/local-exec-daemon.log` 是否出現 `ConnectError (ENOTFOUND)` 或 `watch_outage`。
2. 若公網 DNS（`1.1.1.1`）正常而本機失敗，先執行 `sudo dscacheutil -flushcache; sudo killall -HUP mDNSResponder` 清快取，並檢查 Tailscale DNS（`100.100.100.100`）。
3. 若為上游 gateway 波動，daemon 會在連線恢復後自動記錄 `outcome: "reconnected"`。

## 關窗後 Dock 圖示還在

Grok Bot 1.2.3（2026-11-22），版本更新後要重查：

- 紅色關閉鈕只關視窗，App 繼續跑，Dock 圖示保留（實測）。沒找到可改的設定。
- 從程式邏輯看，⌘Q 只有在 Quick Chat 快捷鍵可用**而且**選單列圖示存在時，才會藏 Dock、留在背景；少一個就會真的退出。
- 這兩項由帳號收到的功能設定控制。設定頁沒有 Quick Chat，就是帳號還沒開放，使用者無法自己打開。
- 只讀程式碼就建議按 ⌘Q，結果 App 直接退出。先確認設定頁有 Quick Chat 再給步驟。
