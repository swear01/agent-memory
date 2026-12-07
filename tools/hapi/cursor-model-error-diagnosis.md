---
title: Cursor session 顯示泛用 "Model error" 時，從 hub 的 modelError 事件讀原始錯誤
scope: tools/hapi
project: hapi
tool: hapi
status: active
confidence: high
evidence: 2026-12-07 從 mazu hub API 讀到 athena 兩個 Cursor session 的 5 筆 modelError 事件，並對照 v0.37.2.1 的分類器原始碼。
created: 2026-12-08
updated: 2026-12-08
tags: [hapi, cursor, acp, model-error, retry, diagnosis]
---

## 觸發

Cursor session 的回合中途停住，Web 顯示標題只有 "Model error"，要再送一則訊息才會繼續。

## 判讀

- "Model error" 是分類器兜底規則 `unknown_t_prefix` 的標題（`hub/src/notifications/modelErrorCopy.ts`）。它代表 HAPI 不認得這句 `Error: T:` 或 `Error: RetriableError:` 的字眼，並不是 Cursor 回報模型壞掉。兜底規則自上游 #1522 起固定 `transient: false`，所以不會自動重試，也不會 auto-bridge。
- 能自動重試的字眼要同時出現在兩處：`cli/src/cursor/cursorAutoRetry.ts` 的 `RETRYABLE_CURSOR_ERROR`，以及 `cursorAgentMessageClassifier.ts` 的 `PATTERNS`（排在兜底規則之前）。只補一邊會變成「重試後仍報不可重試」或「可重試卻不重試」。

## 怎麼找到原始錯誤

1. 走 [mazu 的 loopback API](mazu-readonly-data-access.md) 讀該 session 的訊息分頁，在原始內容裡找 `"modelError"` 事件，讀它的 `kind`、`transient` 和 raw 文字。用錯誤關鍵字過濾訊息會漏掉，因為字眼正是未知的那個。
2. Mac 上的 `~/.hapi/hapi.db` 不是實際的 hub；`~/.hapi/logs` 檔案多到 `ls`、`find` 要跑幾分鐘，別從那裡查。

## 2026-12 的案例

`Error: RetriableError: Stream ended without turnEnded — connection likely dropped mid-stream`：cursor-agent 與 Cursor 後端的串流中途斷線。athena 兩天內 5 次，9 月在 mazu 也有 2 次。修正在 [tiann/hapi#2821](https://github.com/tiann/hapi/pull/2821)（issue #2820），歸類為 `connection_stalled`。維護版從 v0.37.3.2 起帶入（2026-12-08 部署），v0.37.2.1、v0.37.3.1 與上游 v0.37.3 都不含；升級前就在跑的 session 仍用舊 binary，要等 inactive 後 resume 才會有重試；要確認某台機器是否已修，照 [installed-fix-membership](installed-fix-membership.md) 查實際安裝的版本，不要只看 PR 狀態。串流斷線無法人為觸發，驗證只能靠單元測試和下次實際發生時的行為。
