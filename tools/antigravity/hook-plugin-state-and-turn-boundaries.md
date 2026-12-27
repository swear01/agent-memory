---
title: "Antigravity hook 插件：設定改了沒作用、子代理也觸發、重播上一輪回覆"
scope: tools/antigravity
status: active
updated: 2026-12-28
tags: [antigravity, hooks, PLUGIN_DATA, Stop, subagent, state]
---

2026-11 在桌面版實測，例子是用 `Stop` hook 在回覆完成後朗讀的插件，同一支腳本另有 CLI 開關。

## CLI 說已關閉，hook 卻照跑

- **原因**：Antigravity 只在執行 hook 時注入 `PLUGIN_DATA`（指向 `~/.gemini/antigravity/plugin_data/<插件>`）。手動或由 skill 執行時沒有這個變數。腳本若寫成「有 `PLUGIN_DATA` 就用它，否則用 `~/.cache/...`」，兩邊會讀寫不同目錄，hook 就一直用預設值。
- **修法**：hook 與 CLI 固定用同一個目錄，並刪掉舊目錄的狀態檔。分別在有、沒有 `PLUGIN_DATA` 的環境執行 `--status`，路徑和值要相同。

## Stop hook 讀對話紀錄時的界線

- 子代理結束也會觸發 `Stop`，可能把內部回報當成給使用者的回覆。該輪紀錄沒有 `USER_INPUT` 就預設略過。
- 某一輪以工具結束、沒有文字時，「找最後一則回覆」會拿到上一輪的內容。遇到新的 `USER_INPUT` 或 `SYSTEM_MESSAGE` 就要清空暫存的回覆。
- 當時只有回覆前的 `PreInvocation` 和整輪結束的 `Stop` 可用，紀錄也在整輪寫完才落盤，做不到一邊輸出一邊處理。新版先重查。

## 多個對話共用背景行程

- PID 只存一份全域檔時，在 B 對話送出訊息會停掉 A 對話的工作。狀態依 `conversationId` 分開；解除單一對話的靜音不要順手刪掉全域靜音檔。
- 啟動子行程後由父行程立刻寫 PID 檔，等子行程自己寫會有一段時間停不掉它。
私人細節：私人庫 `tools/antigravity/fleet-and-preferences.md`
