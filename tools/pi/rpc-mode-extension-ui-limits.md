---
title: Pi RPC 模式（例如 HAPI）的前端：哪些 extension UI 能用、串流中途的 API 錯誤在哪個事件
scope: tools/pi
status: active
updated: 2026-12-28
tags: [pi, extension, rpc, hapi]
---

# Pi extension 在 RPC 模式裡哪些 UI 能用

`pi --mode rpc` 會照常載入 `~/.pi/agent` 的 extension 和 packages。HAPI 用的就是這個模式。extension 裝了卻看不到畫面時，先分清是 Pi 沒送，還是 client 沒顯示。2026-12-12 用小 extension 實測：

| 機制 | RPC 模式 |
|---|---|
| `setStatus`、`setWidget` | 會送出。HAPI 當時只記 debug log 就丟掉，修正在 [#2909](https://github.com/tiann/hapi/pull/2909) |
| `pi.sendMessage`（`role: "custom"`） | 會送出。HAPI 當時不顯示，修正在 [#2908](https://github.com/tiann/hapi/pull/2908) |
| `ctx.ui.custom()` | 直接回傳 `undefined`，client 補不了。改用 `select`（`confirm`、`input`、`editor` 也會送出） |
| `registerShortcut`、`onTerminalInput`、`registerMessageRenderer` | 只在終端機有意義 |

兩個 PR 在 2026-12-13 都未合併，先查狀態。

## API key 失效、529 或斷線時，前端只看到停下來

指令被拒（`response` 帶 `success:false`）和工具失敗（`tool_execution_end` 帶 `isError`）走另外的路徑，看得到那兩種不代表這種也有處理。以 Pi 0.84.1 的 `agent-loop.js` 為準：

- 錯誤**不會**以 `message_update` 送出。型別定義裡有 `{type:'error'}` 的 assistantMessageEvent，照型別去接會接不到。
- 失敗的 assistant message 帶 `stopReason: 'error'` 和 `errorMessage`，在 `message_end` 與 `turn_end` 各出現一次。在 `message_end` 取錯誤，`turn_end` 只當備援，以旗標避免顯示兩次，每個新訊息重設。
- 使用者主動中止不要顯示成錯誤。`auto_retry_start`／`auto_retry_end` 也帶 `errorMessage`，直接顯示可能洗版。
- 有單元測試，沒有用真實的 API 錯誤驗證。

## 在 client 顯示狀態

在 client 顯示 `setStatus`／`setWidget` 時：去掉 ANSI 色碼；key 來自 extension，用 `Object.hasOwn` 檢查，否則 `__proto__`、`constructor` 會繞過數量上限；更新可能很頻繁，寫入要合併。
