---
title: HAPI session 引用資格應依對話內容判斷
scope: tools/hapi
status: verified
updated: 2026-12-22
---

## 根因與需求

- 引用資格不能只看 `hasSessionTitleSignal`（metadata.name 或 metadata.summary.text）。這個條件原本用來排除啟動失敗的空殼 session，拖曳分支也沿用它。
- 正確規則：未命名但有對話的 session 仍可引用；有名稱但沒有對話的空殼仍排除。顯示名稱、path / ID fallback、搜尋排序與資格須分開。
- `output.data.type = summary` 是標題事件（`apiSession.ts` 會據此寫 metadata.summary），不能視為對話內容。不要與 compact-summary 混淆。

## 已驗證資料流

- 訊息內容可能是 zstd BLOB；不可用 SQL JSON 函式或原始 message count 代替實際內容判斷。role=user 文字／附件與 agent 對話／工具內容可計入；啟動、切換、usage 等 bookkeeping 不可計入。
- SessionCache.refreshSession 覆蓋 reload / 多數 import、merge、rewind，但一般新訊息不一定經過 refresh。Web／Telegram send 與取消會直接經 EventPublisher，不能只改 SyncEngine.handleRealtimeEvent。
- Codex direct import 先建立 cache，再追加內容；新建 session 不發逐筆 message-received，需要寫入完成後 refresh。
- 發布內容資格變更的完整 session 時，使用當下物件快照，避免後續 markMessageQueued 修改同一物件，令 earlier event 的 thinking 狀態被回溯改寫。
- OpenCode clear-abort 直接將 held messages 搬回 source；成功後須刷新 source 與 replacement 的內容資格。正常 clear / merge 已有 messages-invalidated，不能據此假設 abort 也有。

## 測試隔離

平行執行請為每次 invocation 建獨立 `TMPDIR`，避免共用隔離 Hub 產物後被其他套 teardown 移除。見 [測試隔離](parallel-test-tmpdir.md)。

## SQLite iterator

`bad parameter or other API misuse` 的處理見 [Bun SQLite iterator 錯誤](bun-sqlite-iterate-misuse.md)。
