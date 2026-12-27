---
title: Brave／Chromium CDP：/json/version 回 404、讀 DevToolsActivePort 被 macOS 擋、bringToFront 搶焦點、網頁拿不到麥克風
scope: tools/brave
status: active
updated: 2026-12-28
tags: [brave, cdp, chrome-devtools-protocol, tcc]
---

- 從 `brave://inspect/#remote-debugging` 開啟時，埠有在監聽，`/json/version` 卻回 404：這種開法不提供 HTTP 查詢。改讀 profile 根目錄的 `DevToolsActivePort`，第一行是埠，第二行是 WebSocket 路徑。新連線可能要使用者點允許，在同一條連線做完。
- 讀這個檔回 `Operation not permitted`：macOS 擋住 agent 的 App 讀其他 App 的資料，使用者授權後就能讀。不想開權限時，請使用者自己 `cat` 後貼上兩行。
- 滾輪和按鍵事件確實沒送到頁面時才用 `Page.bringToFront`，它會搶走使用者的焦點。在 [Guacamole](../browser/guacamole-cdp-automation.md) 頁面，對隱藏分頁送輸入一直有效。

## macOS：網頁拿不到麥克風

症狀：`getUserMedia({audio:true})` 一直不返回，畫面卡在連線中，也沒有 MediaRecorder。

原因：從背景 daemon 或 CLI 直接啟動的瀏覽器，TCC 會把權限歸責給那個父程式。父程式的 build 缺 `com.apple.security.device.audio-input` 就拿不到麥克風。

做法：停止該測試程序，從 Dock、Finder 或 LaunchServices 正常啟動瀏覽器。檢查：命令列不帶 debug 旗標、原 debug port 不再監聽、系統記錄有 `launchedByLS=1`，且 TCC responsible 是 `com.brave.Browser`。

私人細節：私人庫 `profile/agent-working-preferences.md`
