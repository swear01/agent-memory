---
title: HAPI async message delivery needs explicit settlement and stale-state guards
scope: tools/hapi
tool: HAPI web/CLI/hub
status: active
confidence: high
evidence: >-
  HAPI web and hub tests cover voice/draft reconciliation, queued-send
  settlements, cancellation races, and restart-safe ambiguous delivery.
created: 2026-08-20
updated: 2026-12-22
tags:
  - hapi
  - message-delivery
  - voice
  - concurrency
---

# Contract

Async sends must distinguish a successful commit, a cancellation, and an
ambiguous delivery state. The client must not replay a message or restore a
stale draft merely because an acknowledgement was delayed. The server-side
queue and settlement event are authoritative.

Voice/dictation sends need to reconcile the live composer text with the draft
that was captured when the send began. A failed or delayed send must preserve
both pieces of user text when they differ, then consume the final settlement
only after draft reconciliation. Clearing stale drafts is safe only after the
corresponding send is known to be settled.

Soft-steer and cancel races need epoch/turn guards and explicit reservation
ownership. Consume a reservation at dispatch, restore it only on a confirmed
failure, and make restart/reconnect outcomes idempotent. A late acknowledgement
must not overwrite newer turn state.

Scheduled sends have an admission boundary: they require a local message ID
for acknowledgement and must reject attachments before queueing. Cancellation
is idempotent; a late acknowledgement or failed steer must not restore a
message that was already cancelled.

Treat these as one delivery contract: voice draft recovery, queued-message
settlement, and soft-steer restart handling are different surfaces of the same
stale-state problem.

## Recheck before parking

A steer-RPC race can lose a wakeup while `trySteerActiveTurn` awaits the
app-server reply, before a waiter is installed. Before parking, recheck the
steering mode and whether the queue is nonempty. Re-loop only when no pending
fallback owns the deferred message. Preserve the non-steerable or ended-turn
fallback so it handles the message as a fresh turn.

## Claude 消費訊息前的 flush

若 Claude `nextMessage` 即將取走下一筆，而送出佇列以其他 callback 延後排程，應在共同消費入口等待 `messageQueue.flush()`。驗證真實 callback 與 await 順序，不用微任務／宏任務的一般規則推定交付。

目前只有程式 diff 的證據，未驗證端到端行為或合併。
