---
title: 給 Sixty Four（Electron 遊戲）接 agent API：hook、原生操作與時鐘的坑
scope: tools/games
status: active
updated: 2026-12-28
tags: [sixty-four, electron, mod, automation, ipc, openspeedy]
---

# 給 Sixty Four 接 agent API

## Hook 與存檔

- **找不到 `window.game`。** 1.2.1 renderer 的 `let game` 是 lexical。正常 Steam 啟動走 `main.js → game/index.html → scripts/game.js`，Steam 更新可能覆蓋本地 hook。
- **存檔成功不等於 Steam Cloud 成功。** localStorage `abstractv03<Steam-id>` 與 IPC cloud request 要各自確認。官方選單退出會先 `saveGame()` 再送 IPC quit，main 自己不會補存。遇到 `preventSaving`／`preventCloud` 要如實回報。

## 原生操作語意

- **放置成功卻跳過成本或解鎖。** 原生路徑是 `pickupItem`、hover、`processClick()`。自己的 adapter 要另外驗解鎖、唯一性、plane、成本、格位與升級目標，列出的可用項目要和放置的限制一致。
- **回收後資源沒立刻增加。** 先驗 `canEraseNow()`，選原生 `eraserType`，保留最後一台 excavator 等保護，讀 `getRealPrice(name, true)`，等 VFX 結束才入帳。
- **Pump 長按中途取消。** 原生指標更新會蓋過 hover。每次目標的 native update 前重設 hoveredEntity，並在 `finally` 還原原本的 own/prototype 狀態。Menu 顯示時拒絕世界操作。

## 時鐘、延遲與卡頓

- **用 OpenSpeedy 加速時，外部逾時會失準。** gateway 放在不載入 OpenSpeedy 的獨立 Node 程序，不要在被加速的 main 裡加 timer。
- **回 504 之後動作仍然發生。** 原生 RPC 完成並清理前不要推進佇列，也不要自動重送會改狀態的操作。
- **健康檢查固定多約 14 ms。** 是 Node 內建 fetch 的 idle socket 驗證，見 [Node HTTP 延遲](../node/http-client-latency.md)。
- **畫面和模擬一方停住、另一方仍活著。** 兩種方向都發生過，要同時看實體 canvas、render timestamp、simulation 計數與外部時鐘。
- **高倍數卡頓不一定是音效。** 同程序交錯測有聲、限制音效數與靜音並復測，才分得出 renderer、audio 與 server。

後期玩法數值見 [Sixty Four 後期機制](sixty-four-late-game-mechanics.md)。

私人細節：私人庫 `projects/sixtyfour/electron-agent-api.md`
