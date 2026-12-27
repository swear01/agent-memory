---
title: 背景等待的條件寫錯：太早醒、永遠不醒、沒人叫醒
scope: global/pitfalls
status: active
updated: 2026-12-28
tags: [agent, wait, polling, timeout, exit-code, review, deploy]
---

# 背景等待的條件寫錯

## 太早醒，或沒等到卻回報成功

- **把「已開始」當成結果。** 等 bot review 時，「已排入佇列」「開始審查」的留言，以及自己回覆討論串產生的 review 紀錄，都曾被算成審查結果。除了比對 head SHA，還要限定作者是 bot、check 狀態是 completed。
- **有次數上限的迴圈，等不到也是 exit 0。** `for i in 1 2 3; do test -e f && break; sleep 5; done` 最後執行的是 `sleep`。用 `timeout <秒> bash -c 'until <check>; do sleep <n>; done'`（等到是 0，逾時是 124），或在迴圈後再檢查一次。

## 永遠不醒

- **監看的路徑寫錯，或等「滿 44 行」而工作停在 38 行就結束。** 這種迴圈曾在遠端空轉約 9 天。每個迴圈都設時限，並同時檢查目標程序是否已不在。
- **萬用字元太寬：** `up*activ*` 也吻合 `inactive`。比對完整字串。
- **固定的檔名樣式漏數或多數。** 後來加的工作不會被算到，別人同名的會被算進來。印出目前數到的清單。
- **等共用服務的佇列清空才部署。** 新工作一直進來，一個多小時都沒空過。設等待上限，到時選擇：暫停收件讓它排空，或確認中斷的工作會自動重跑後直接重啟，再逐一核對。
- `pgrep -f` 比對到自己，見 [pgrep -f](../../tools/shell/pgrep-f-self-match.md)。

## 沒人叫醒

委派的 session 推完 PR、回報「在等 review」就結束回合，但 review 完成不一定會喚醒它。委派時寫明由誰等到合併；父 session 收到「還在等」時自己掛等待，或在結果出來後傳訊息叫它繼續。
