---
title: HAPI 派工的自動回覆與 receipt：收到不等於做完
scope: tools/hapi
status: active
updated: 2026-12-31
tags: [hapi, codex, claude, spawn-peer, ping-peer, inspect-peer, waitForReply, receipt, deliveryMode]
---

# HAPI 派工的自動回覆與 receipt

## 機制

- MCP 的 `spawn_peer` 與 `ping_peer` 都能用 `replyVia="hub"`，由 hub 在對方當輪結束時送回通知，呼叫端重啟也不影響訂閱。`replyVia="caller"`（同 `waitForReply=true`）則靠呼叫端 CLI 等待，重啟後要用 `inspect_peer` 補查。
- 訂閱針對當輪，不保證只有一則通知，也不會持續監看後續回合。Parent 標記不等於訂閱，CLI 的 `--wait` 也只等到啟動或投遞完成。
- 上游 `6f7420aa6` 的 `ping_peer(auto)` 在送出前用最新 session 狀態選一次 Queue 或 Steer。忙碌中的 Claude/Codex 若未回報 `steeringActive`，這筆會排隊，之後不會再提升。回覆送回父 session 時固定走 Queue。查個案時先看方向、`localId` 與 `steerNote`。[去程](https://github.com/tiann/hapi/blob/6f7420aa6/cli/src/modules/pingPeer/pingPeer.ts#L800-L827) [回程](https://github.com/tiann/hapi/blob/6f7420aa6/cli/src/modules/pingPeer/pingPeer.ts#L1293-L1302)
- Grok 與 Pi 的差異見 [Grok 自動喚醒](grok-auto-wake-receipt-gap.md)、[Pi 結束訊號](pi-turn-completion-signals.md)。

## 子 session 說「還在跑」就用掉了通知

收到的回覆只是進度時，立刻再用 `ping_peer(waitForReply=true)` 訂閱一次，請它做完再回；不訂閱就不會再有通知，曾兩邊閒置超過 10 小時。反覆催只會得到更多「還在等」。

## 收到的通知怎麼判讀

先用 `inspect_peer` 往前讀幾則、看現在的狀態；不要只憑通知重派，或回報「沒有結果」。

| 通知 | 常見的實情 |
|---|---|
| `stopped without replying` | 已經回覆完、在等背景工作、已開始下一輪，或是封存觸發的通知 |
| `Claude AI usage limit warning\|…` | 可能前面已有成果，也可能後面緊接 `Claude AI usage limit reached` 或 `You've hit your 5-hour limit`，本輪根本沒做完 |
| `Not logged in · Please run /login` | 該 Claude 沒登入，什麼都沒做 |
| `finished its turn` 引用很舊的一句話 | 長工作的 worker 會這樣，可能仍在做，也可能早已交件（根因未查） |
| `has not finished after 6h; check it with inspect_peer` | 連續工作的 session 和已封存的 session 都會觸發，而且會重複 |
| 合併前的進度排在合併通知之後 | 訊息晚到；先核對 PR 與主線 |

`inspect_peer` 的參數是 `sessionIdPrefix`；傳 `sessionId` 會回 `-32602 Input validation error`。依通知中的 session ID 核對最後一則派工之後的訊息。換人接手後，舊 session 的限額通知可能晚到，不代表新 session 也被限額。

如果前一輪停在「即將送出」，先確認原執行者和自動重試都已停下，再由單一接手者重載目標服務，核對伺服器端紀錄。結果不明就停，不要把限額或斷線當成送出失敗而重送。

## 長報告

- `inspect_peer` 每則只顯示前 1,200 個 UTF-16 單位，自動送回的訊息也可能不完整，所以長內容寫成檔案，訊息只回結論和路徑。
- 對方讀不到檔案時，一輪只貼一段，開頭標「第 n/N 段」，等對方回「下一段」再貼。同一輪連貼多則，對方只看得到最後一則。
