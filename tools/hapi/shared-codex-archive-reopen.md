---
title: Shared Codex archive 與 reopen
scope: tools/hapi
status: active
created: 2026-12-22
updated: 2026-12-22
tags:
  - hapi
  - codex
  - archive
  - reopen
---

## Codex 最後 root 的首次 archive 誤報失敗

症狀：Shared Codex runtime 的 KillSession 已把指定 root binding 設為 inactive，但 runner tracking 隨清理消失時，第一次 archive 仍報失敗。原因是 `startRunner` 的 stop confirmation 原先只在還有 sibling 或 protected PID 時讀取 binding。最後一個 root 沒有 sibling 且 wrapper 尚在收尾時，會落入 `unknown`；Hub 已有原生封存證據，但 archive 仍失敗。

上游 PR `tiann/hapi#1930`（head `86abb6b8a5667d055d5de0c355fd6a7c6a60c8b3`）將 registry binding 的確認移出 sibling 條件：inactive binding 可確認指定 root 已封存；active binding 仍回 still_alive；absent binding 且沒有其他退出證據仍保持 unknown。Sibling 存在本身不是封存證明，也不能停掉共用 wrapper 的其他 roots。這是官方 main 也有的 runner 問題，與未合併的 #1771（fresh-remit binding 整合缺口）分開。

七個 stopSession 回歸案例與上游 CI、Codex review 已通過；查核時 PR 仍 OPEN、未合併。舊未部署主機或其他 Agent 的封存結果仍須個別驗證。

## Shared Codex 升版時的 archive 與 reopen（0.36.7.1）

- 封存再重開可以保留 HAPI ID、Codex native thread ID、已送出的歷史、標題、置頂及排程文字。
- 即使 session 閒置，archive 仍會移除已上傳但未送出的 composer 附件。忙碌案例也接受 archive，排隊文字可能仍在而附件檔已消失。Archive API 沒有原子的 idle 條件，先讀 `thinking=false` 再封存有競態。Fleet 升版時保留仍執行的 child 與其 runtime，讓它自然退出。
- 同時確認 Hub inactive 與舊程序已退出後，可用 `POST /api/sessions/<id>/reopen` 啟動原 session，無須注入訊息。收到成功回應後，讀回回傳的 session ID、比對舊 PID／start marker，並核對新程序的版本。隔離測試中，重開後 Hub 曾先顯示 active，再更新 `metadata.hostPid`。
- 直接執行 `hapi hub --help` 在此版本可啟動 Hub。查參數時優先讀對應原始碼。測試啟動時指定隔離 `HAPI_HOME` 與 loopback port。

[版本來源](https://github.com/swear01/hapi/releases/tag/v0.36.7.1)
