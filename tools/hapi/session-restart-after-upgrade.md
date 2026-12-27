---
title: HAPI 升級後，已開的 session 仍跑舊版：自動換版、手動重啟與會遺失的東西
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, upgrade, session, restart, HAPI_AUTO_RESTART_SESSIONS]
---

# HAPI 升級後，已開的 session 仍跑舊版

自動換版來自上游 [#3078](https://github.com/tiann/hapi/pull/3078)、[#3079](https://github.com/tiann/hapi/pull/3079)、[#3080](https://github.com/tiann/hapi/pull/3080)，三個要一起帶。2026-12-26 時 #3079、#3080 尚未併入上游，只在帶了這些 PR 的維護版上有。

## 行為

- Session 閒置滿約 60 秒才換，每台機器一次一個。有回合、背景工作、終端機或待答問題時會等。
- 只要有一個沒有成功回來，那台就停止自動換版，其餘要手動按「重啟」。
- hub 設 `HAPI_AUTO_RESTART_SESSIONS=0` 關閉。
- 舊 session 自己也要支援這個功能，看的是 session 開啟時的版本，不是 runner 或 hub 的。第一次升到有此功能的版本時，舊的只能手動換。

## 換版前要知道的副作用

- 換版等於封存再重開：上傳到該 session 的檔案會從機器上刪除，已送出的也一樣（之後的修法是保留目錄給下一個程序，先查版本）。已上傳但未送出的附件也會消失，排隊的文字可能還在而檔案已不見。
- 聊天裡貼出的圖片可能變成無法顯示，見 [圖片 unavailable](displayed-image-unavailable.md)。
- 封存 API 不檢查是否閒置：讀到 `thinking=false` 後再封存，中間仍可能開始新的一輪。
- 重開會中斷 Codex 的背景終端、agent 內部的計時器和 session 底下的子程序；Hub 顯示閒置也可能有，先查子程序。`hapi job run --detach` 與 `nohup` 的工作會繼續跑；沒加 `--detach` 的未測。
- 手動用 archive 再 resume 時，先到那台主機用 `ps -p <pid>` 確認舊程序真的結束。封存後 `metadata.hostPid` 可能一直留著舊值，不能等它消失，也不能只憑它判斷。沒確認就 resume 曾讓 session 離線。session 不能這樣換自己：封存後沒有人執行 resume。只想重開而不送訊息，用 `POST /api/sessions/<id>/reopen`，以回傳的 session ID 為準。
- 家目錄在慢的 NFS 上時先不要換版：讀 `~/.claude.json` 一次卡約 100 秒，Claude session 會被判定重啟失敗，之後才自己回來。Codex 見 [Codex 與 NFS 冷啟動](codex-nfs-cold-start.md)。
- 審查指出、當時尚未修：重啟途中按封存，session 可能又被開回來；強制重啟可能連共用同一程序的其他 session 也停掉。

## 實作或審查這個功能時

- **runner 回報啟動成功，其實沒有新程序。** 新 runner 記住「啟動成功」的快取，舊程序在停止途中自己結束後，要到下次 heartbeat 才清。停止後一確認舊程序不在就清掉快取。
- runner 換手的約 0.2 秒內送出停止，會送到舊 runner，新 runner 以為 session 還活著而拒絕啟動。換手後先等 10 秒。
- 等待心跳的期限不能等於心跳間隔，否則閒置 session 可能一直換不成。
- 先列完所有會把東西交給舊程式的入口：送訊息、重送、排程訊息、Steer、上傳、權限回覆、改設定、rewind、開終端機、封存、刪除。只擋一般送訊息不夠。
- 舊程式結束時會刪自己的上傳目錄。追蹤「哪些檔案還沒用到」補了三輪仍有漏洞；改成被 signal 終止時一律保留、由下一個程序接手才解決。
- 停止後不論取消、逾時或啟動失敗，都要先確認程序不在，才能恢復或刪除。對話還沒接上（Pi、Codex、Cursor）不能算重啟完成。

## 測試

- 用真的編譯版反覆重啟；自動測試全綠時仍有三分之一停住。
- 要測「停止後立刻有使用者訊息」：早期版本 3 秒後重試停止，會殺掉剛被訊息叫醒的 session，hub 卻把訊息標成已處理。`hostPid` 在新程序卡住時是舊值，不能用來判斷。
