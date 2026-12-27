---
title: HAPI 訊息層 Fork／Rewind：原生歷史與 HAPI transcript 的一致性，以及 Cursor 的做法
scope: tools/hapi
status: needs-review
updated: 2026-12-28
tags: [hapi, fork, rewind, history, consistency, cursor, acp]
---

# HAPI 訊息層 Fork／Rewind 的一致性

## HAPI 端的缺口

來自 2026-07-31 對 #965／#1263 當時 head（`24f55f90`）的唯讀審查，沒有實跑，也未核對後來是否合併。動手前先讀現行程式。

當時的錯誤：child 沒有繼承歷史定位資料（`conversationHistoryPoints` 等）；複製前綴時把待送的排程訊息也複製過去，而且用 `seq` 切，不是用實際執行順序；先改了原生歷史，才檢查 HAPI 端的邊界存在；per-session 鎖只擋同一個 API 重入，沒納入一般送訊息和到期的排程訊息。

當時仍未解：Claude 的 fork 延到第一則 prompt 才建立，中間來源 session 的新對話可能混進 child；Codex 的 turn 對應表只在記憶體，relaunch 後可能沒有 fork 點；rewind 不是原子操作，原生成功、HAPI 截斷失敗時兩邊分歧。審查建議從原生歷史重建，或標記該 session 已分歧並禁止再做歷史操作。

## Cursor

- `cursor-agent 2026.11.22-e9042b2` 的 ACP `session/fork`、`session/rewind` 回 `-32601`，但 CLI 的 `/fork`、`/rewind` 可用。
- 可行做法（[#2649](https://github.com/tiann/hapi/pull/2649)，上游已關閉）：複製原生會話 store 成獨立副本，讓 ACP 用 `session/load` 載入驗證，成功後 Hub 才一起更新會話綁定與逐字稿，來源不動。
- 只有本次執行中能對應到原生 checkpoint 的訊息可以當分界，對不到的回 409。
- CLI 的 conversation-only rewind 只切換歷史根節點再重新載入，**不會還原工作區檔案**。
- 已驗證：兩種副本都能重播，目前位置的 Fork 走完整 HTTP 路徑成功。未驗證：含真實 Cursor 的整條 rewind HTTP 路徑，以及 rewind 後模型續答。
- 原生 store 是內部格式，Cursor 升版後要重測。
