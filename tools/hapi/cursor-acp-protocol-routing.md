---
title: HAPI Cursor session 的 ACP／舊協定分流，與等批准時看起來仍在執行
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, cursor, acp, stream-json, resume, migration, permission, configOptions]
---

# HAPI Cursor session 的協定與狀態

## 改 launcher 或 metadata 時

- 舊的 `stream-json` session 不可偷偷用 ACP 載入，ACP 載入失敗也不可退回舊協定；要明確報錯。
- 舊轉 ACP 只在 ACP session ready 後才算成功。失敗時保留來源，不可刪除或合併舊的列。
- `cursorSessionId` 和 `cursorSessionProtocol` 是一對。寫入新 ID 時要丟掉舊 protocol；沒帶這一對的更新則兩者都沿用，封存與恢復才可用。
- 新 ACP session 要先把 ACP ID 寫進 metadata 再開始第一輪，否則 hub 重啟後就找不回來。
- CLI 的模型標籤不是 ACP 的 wire ID。只有 base 的 SKU 對到含 fast 變體的 catalog 時，選明確的 `fast=false`。

## 一直顯示執行中，檔案卻不再更新

可能在等工具批准：`active=true/thinking=true` 不代表還在推理。

- Default mode 不會自動批准 Write，聊天裡的文字授權也不算；切換 mode 未證明能解除既有的 pending。
- Log 有 `Ignoring invalid agentState value from ack`，或只剩最後一筆請求：見 [權限傳遞錯誤](permission-question-wire-contracts.md)，不是檔案系統拒寫。

## 啟動參數指定的模型沒有生效

Log 說 model 不在 configOptions 並 skipping 時，argv 帶的模型（例如 `cursor-grok-4.6-medium`）沒有套用。以 ACP session 的回讀為準。
