---
title: HAPI 的 Pi session 一輪結束沒有 ready，用 hub 的 thinking 判斷
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, pi, ready, waitForReply, notification]
---

# Pi session 一輪結束沒有 `ready`

症狀：派給 Pi 的 peer 做完了，`waitForReply` 的 caller 模式沒有回覆；也收不到「做完了」推播。

原因：Pi launcher 一輪結束時不送 `ready`。Pi 不把 lifecycle 綁到觸發它的 prompt，在 launcher 裡判斷 `ready` 的時機經過多輪修正，仍有時序邊角（tiann/hapi#2907 已關閉）。不要再從這個方向修。

改用 hub 看到的 `thinking` 轉換，每種 agent 都適用：

- 派工回覆：flavor 不在 `PEER_REPLY_FLAVORS` 時，caller 模式改走 hub receipt（tiann/hapi#2914）。
- 推播：由 hub 的 NotificationHub 在 `thinking` 從 true 變 false 時送出（tiann/hapi#2915）。標題建議本來就走這個轉換。

還沒裝到這些修正的版本，用 `inspect_peer` 看 `thinking: false` 和最後一則訊息。

## 派給 Pi 的工作失敗，而且沒有 Pi 的文字

- 先明確指定一個確定可用的模型。沒指定模型的 Pi session 曾連續逾時、remit `failed`，指定後同樣的查核就正常（「預設模型不可用」是推論）。
- `inspect-peer` 只列出 CLI 認得的文字，沒有 agent 文字不等於沒做事；重派寫入前先讀回目標。
- 長的寫入工作指定模型後仍可能逾時（兩次都等了 10 分鐘，讀回沒有變更），先縮成小步驟。

相關：[自動回覆與 receipt](codex-peer-reply-protocol.md)。

私人細節：用 `qmd.sh --private` 搜尋「HAPI 產品偏好」。
