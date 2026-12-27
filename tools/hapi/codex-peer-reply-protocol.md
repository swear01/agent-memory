---
title: HAPI 派工的自動回覆與 receipt：收到不等於做完
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, codex, claude, spawn-peer, ping-peer, inspect-peer, waitForReply, receipt, deliveryMode]
---

# HAPI 派工的自動回覆與 receipt

## 機制

- 用 MCP `spawn_peer(..., waitForReply=true)` 派工後，子 session **一結束當輪**，HAPI 就把那一輪的最後一則訊息排進呼叫者的對話。追問用 `ping_peer(waitForReply=true, deliveryMode=queue)`，回覆一樣會自動送回。
- 每次訂閱只送一次，之後的回合沒有人監看。Parent 標記不會訂閱後續回合，CLI 的 `--wait` 也只等到啟動或投遞完成。只用 CLI 時，約定子 session 完成後主動 `ping-peer <parent> --delivery-mode queue`。
- 呼叫端 CLI 每 10 秒檢查一次訂閱，最長 6 小時。CLI 一重啟，等待中的回覆就會遺失，要依任務表逐一 `inspect-peer` 補收。
- 上游 `6f7420aa6` 的 `ping_peer(auto)` 在送出前用最新 session 狀態選一次 Queue 或 Steer。忙碌中的 Claude/Codex 若未回報 `steeringActive`，這筆會排隊，之後不會再提升。回覆送回父 session 時固定走 Queue。查個案時先看方向、`localId` 與 `steerNote`。[去程](https://github.com/tiann/hapi/blob/6f7420aa6/cli/src/modules/pingPeer/pingPeer.ts#L800-L827) [回程](https://github.com/tiann/hapi/blob/6f7420aa6/cli/src/modules/pingPeer/pingPeer.ts#L1293-L1302)
- Grok 與 Pi 的差異見 [Grok 自動喚醒](grok-auto-wake-receipt-gap.md)、[Pi 結束訊號](pi-turn-completion-signals.md)。

## 子 session 說「還在跑」就用掉了通知

收到的回覆只是進度時，立刻再用 `ping_peer(waitForReply=true)` 訂閱一次，請它做完再回；不訂閱就不會再有通知，曾兩邊閒置超過 10 小時。反覆催只會得到更多「還在等」。

## 收到的通知怎麼判讀

先用 `inspect_peer` 往前讀幾則、看現在的狀態；不要只憑通知重派，或回報「沒有結果」。

| 通知 | 常見的實情 |
|---|---|
| `stopped without replying` | 已經回覆完、在等背景工作、已開始下一輪，或是封存觸發的通知 |
| 內容是 `Claude AI usage limit warning\|…` | 只是最後一則；真正的答案在前一則 |
| `Not logged in · Please run /login` | 該 Claude 沒登入，什麼都沒做 |
| `finished its turn` 引用很舊的一句話 | 長工作的 worker 會這樣，可能仍在做，也可能早已交件（根因未查） |
| `has not finished after 6h; check it with inspect_peer` | 連續工作的 session 和已封存的 session 都會觸發，而且會重複 |
| 合併前的進度排在合併通知之後 | 訊息晚到；先核對 PR 與主線 |

`inspect_peer` 的參數是 `sessionIdPrefix`；傳 `sessionId` 會回 `-32602 Input validation error`。

## 長報告

- `inspect_peer` 每則只顯示前 1,200 個 UTF-16 單位，自動送回的訊息也可能不完整，所以長內容寫成檔案，訊息只回結論和路徑。
- 對方讀不到檔案時，一輪只貼一段，開頭標「第 n/N 段」，等對方回「下一段」再貼。同一輪連貼多則，對方只看得到最後一則。