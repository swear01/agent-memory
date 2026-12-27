---
title: HAPI Codex 歷史重複：resume 後整段再出現一次，或一則輸入顯示兩列
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, codex, resume, replay, duplicate, localId, metadata]
---

# HAPI Codex 歷史重複

先確認執行中的版本是否含下列修正。改這段程式時注意各節的限制。

一則輸入在 Hub 顯示兩列：`webapp` row 的 `localId` 為 null，又來一筆帶 UUID 的 `cli` mirror。首次 storage 前就要固定 `localId`（[#2069](https://github.com/tiann/hapi/pull/2069)、[#1436](https://github.com/tiann/hapi/pull/1436) 已修）。

## Resume 後整段歷史重複，時間變成 resume 當下

由 [#2099](https://github.com/tiann/hapi/pull/2099) 修正（issue #2086）。

- 原因：`runCodex` 走 shared projection（`cli/src/codex/shared/`），bind 時 replay 整個 native thread，靠 `codex:<thread>:...` 的 stable localId 讓 hub 去重。舊 launcher 寫的 agent row `local_id` 是 NULL，所以全部重插。
- 修法：bootstrap 把 row 標為 legacy，首次 bind 把該 thread 既有的 turn id 記進 `metadata.codexLegacyTurns`。replay 只略過這些 turn。標記寫不進去就拒絕 bind，不靜默重複。
- 判斷 legacy 的時機：bootstrap 會先把 `capabilities.concurrentClients` 改成 true，而它正是 shared launcher 的來源標記。所以必須在 `bootstrapExistingSession` 的同一次 metadata 寫入裡，從原始 row 判斷並寫 marker；capture 成功才清掉。
- 新 binding 要把空的 legacy 記錄和 `codexSessionId` 同一次寫，否則中斷的首次 import 會被誤判成 legacy。
- 子 thread 讀失敗時，該 thread 之後整段重播：可能重複舊 row 一次，但不會藏掉後續 turn。

## 用量或耗時掛到錯的回合

Duration 用獨立的 `turn_duration` metadata；重送 token_count 會重算用量。持久化的尾頁可能缺起始 user row，用 native turn ID 關聯，避免舊 turn 覆寫較新的 usage。
