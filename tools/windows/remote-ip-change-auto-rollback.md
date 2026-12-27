---
title: 路由器 DHCP 保留顯示「此 IP 已保留給另一個裝置」：可能是剛才那筆已經存進去
scope: tools/windows
status: active
updated: 2026-12-28
tags: [windows, dhcp, static-ip, router]
---

# 路由器 DHCP 保留

路由器頁面顯示「此 IP 已保留給另一個裝置」時，可能是剛才那筆已經存進去，先重新進頁面看清單再決定要不要重做。保留綁的是那張網卡的 MAC，換成有線網路就不適用。

遠端改網卡 IP 用排程任務套用並自動還原：套用成功過一次；還原分支沒有真的觸發過。

私人細節：用 `qmd.sh --private` 搜尋「remote ip change auto rollback」。
