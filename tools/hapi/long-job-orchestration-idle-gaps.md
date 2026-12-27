---
title: "多個 HAPI session 跑長時間工作：避免空轉、輪詢浪費與沒有盡頭的等待"
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, orchestration, wake-on-terminal, polling, watchdog, waiting]
---

# 多個 HAPI session 跑長時間工作

情境：一個主控 session 派工給幾個執行 session，工作是數小時的背景程序。回覆通知的判讀見 [自動回覆與 receipt](codex-peer-reply-protocol.md)。

## 工作結束了，沒有人被叫醒

症狀：機器或流程閒置數小時。`nohup` 丟出去的工作結束時不會通知任何 session；每個階段都用 `hapi job run --detach --wake-on-terminal` 啟動，另外：

- 放一支純 bash 的保底監看：所有 session 都閒置超過 20 分鐘、工作卻已結束時，只通知主控一次。只看 session 是否存在看不出來。
- 監看對象的 session ID 放在檔案，每圈重讀，換人不必重啟。要改腳本就另存新檔再換上，不要改正在執行的那份。

## 輪詢浪費

一天 866 輪中多數沒有新資訊，來源是定時器、互傳的心跳，以及 `pgrep -f` 比對到自己的等待迴圈（見 [pgrep -f 比對到自己](../shell/pgrep-f-self-match.md)）。

工作結束時寫 `job.rc`，等待只看這個檔。取消定時器和心跳，只在完成、失敗或需要決定時傳訊息。

## 等待要有期限

- 「等主機負載降下來再重測」可能沒有盡頭：量測早已跑完，負載卻一直上升，報告一直沒寫。派工時給重測次數上限和交報告的期限，超過就標明當時負載並交出現有數據。
- 等 review 服務也一樣，例如 20 分鐘沒結果就改用另一個 reviewer。

## 交接

- 交接「已修改」的檔案時附上和原檔的 diff。曾有一份交接檔與原檔完全相同，下游白跑一輪。
- `/goal` 用訊息送到遠端 session 只會被當成一般文字（Codex 的 `/goal resume` 例外，見 [改 Codex 模型](codex-model-change-api.md)）。
- 諮詢用的 session 若以需核准或 plan 模式開啟會停住，見 [權限模式與卡住的核准](spawn-permission-mode-stuck.md)。
