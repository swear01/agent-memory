---
title: 遊戲 mod 的外部控制 bridge：寫入失敗怎麼分類、持續動作怎麼停
scope: tools/games
status: active
updated: 2026-12-28
tags: [mod, bridge, cli, uuid]
---

- 外層 harness 的時限比 launcher 短時，先延長外層。寫入狀態不明時先查遊戲狀態，要重送就沿用同一個 UUID，不要換新的。
- **寫入失敗分兩種。** 執行前就拒絕的（空快捷列、沒有目標）回 cancelled；進入遊戲 callback 後的例外回 uncertain，不能自動重送，也不要廣泛 catch 後當成 cancelled。
- 持續動作用有期限的 lease，停止時下一個 tick 送中性控制。失焦、切換人物、撤權都讓排隊中的控制失效。
- HTTP 與 TCP 兩種傳輸要共用權限和重複寫入防護，並交叉測試。

Valheim 的控制方法見 [角色控制](valheim-character-control-modding.md)。

私人細節：用 `qmd.sh --private` 搜尋「ValheimCli release verification」
