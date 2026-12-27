---
title: Cursor session 顯示泛用 "Model error" 時，從 hub 的 modelError 事件讀原始錯誤
scope: tools/hapi
project: hapi
tool: hapi
status: active
confidence: high
evidence: 2026-12-07 從 hub API 讀到兩個 Cursor session 的 5 筆 modelError 事件，並對照 fork 版 v0.37.2.1 的分類器原始碼。
created: 2026-12-08
updated: 2026-12-28
tags: [hapi, cursor, acp, model-error, retry, diagnosis]
---

## 觸發

Cursor session 的回合中途停住，Web 顯示標題只有 "Model error"，要再送一則訊息才會繼續。

## 判讀

- "Model error" 是分類器兜底規則 `unknown_t_prefix` 的標題（`hub/src/notifications/modelErrorCopy.ts`）。它代表 HAPI 不認得這句 `Error: T:` 或 `Error: RetriableError:` 的字眼，並不是 Cursor 回報模型壞掉。兜底規則固定 `transient: false`，所以不會自動重試，也不會 auto-bridge。
- 能自動重試的字眼要同時出現在兩處：`cli/src/cursor/cursorAutoRetry.ts` 的 `RETRYABLE_CURSOR_ERROR`，以及 `cursorAgentMessageClassifier.ts` 的 `PATTERNS`（排在兜底規則之前）。只補一邊會變成「重試後仍報不可重試」或「可重試卻不重試」。

## 怎麼找到原始錯誤

1. 走 [hub 的唯讀 API](hub-read-only-api.md) 讀該 session 的訊息分頁，在原始內容裡找 `"modelError"` 事件，讀它的 `kind`、`transient` 和 raw 文字。用錯誤關鍵字過濾訊息會漏掉，因為字眼正是未知的那個。
2. 只跑 runner 的機器上，`~/.hapi/hapi.db` 不是實際的 hub 資料；`~/.hapi/logs` 檔案可能多到 `ls`、`find` 要跑幾分鐘，別從那裡查。

## 串流斷線的案例

`Error: RetriableError: Stream ended without turnEnded — connection likely dropped mid-stream`：cursor-agent 與 Cursor 後端的串流中途斷線。修正把這類錯誤歸為 `connection_stalled`。上游 v0.37.3 不含此修正。升級前就在跑的 session 仍用舊 binary，要等 inactive 後 resume 才會重試。要確認某台機器是否已修，查實際安裝的產物有沒有這個修正：PR 未合併時維護版可能已另外帶入，版號較新也可能沒有。斷線無法人為觸發，只能靠單元測試和下次實際發生時驗證。

私人細節：用 `qmd.sh --private` 搜尋「HAPI 維護版帶了哪些修正」。
