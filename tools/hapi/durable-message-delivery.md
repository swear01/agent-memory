---
title: HAPI 訊息送出與 Steer 的實作契約：重複送出、草稿被還原、取消後又出現、Steer 一直待處理
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, message-delivery, steer, queue, voice, draft, concurrency, stream-json]
---

# HAPI 訊息送出與 Steer 的實作契約

各 agent 能否插話、版本相容（新 Web 碰到舊 Hub 回 400）見 [執行中訊息交付](../agent-collaboration/mid-turn-message-delivery.md)。這裡是改 web／CLI／hub 送出流程時要守的規則。

## 送出與取消

- 確認遲到不等於失敗：不可重播訊息或還原舊草稿，以伺服器的佇列和 settlement 事件為準。遲到的 ack 或失敗的 steer 不可把已取消的訊息放回來。
- 語音送出時，畫面上的草稿可能已和開始時不同。失敗或延遲時兩份文字都要保留，對帳後才消費最後的 settlement；確認該次送出已 settle 才清舊草稿。
- 排程送出必須有 local message ID，並在入佇列前拒絕附件。

## Steer

- 進 Hub、RPC 接受、agent 讀入是三個時點。Claude remote 等 prompt UUID 的讀入回音才報 `Steered`；Codex 在 RPC 接受時就回報，早於原生 user message。
- Steer 待確認時，暫停重按、編輯與取消，pending 要跨 reload 保留。ACP abort 的 `stopReason: cancelled` 當成結果不明，不可自動重播（[#1981](https://github.com/tiann/hapi/pull/1981)、[#2229](https://github.com/tiann/hapi/pull/2229)）。
- Reservation 在 dispatch 時消費，確認失敗才還原，並用 epoch／turn 檢查，避免遲到的 ack 覆寫較新的回合。
- **漏掉一次喚醒**：`trySteerActiveTurn` 等 app-server 回覆時，waiter 還沒裝上。進入等待前重查 steering 模式與佇列是否非空；只有沒有 pending fallback 擁有該訊息時才重跑迴圈。回合已結束或不可 steer 時，保留原本的 fallback，當成新回合處理。

## Claude stream-json

- Claude Code 2.1.302：在最後回覆期間才送入的訊息，可能在第一筆 `result` 之後另開一輪。wrapper 不能只憑第一筆 `result` 宣告 ready。
- `nextMessage` 取走下一筆前，在共同的消費入口等待 `messageQueue.flush()`；用真實 callback 與 await 順序驗證（只有程式 diff 的證據，未驗證端到端）。
