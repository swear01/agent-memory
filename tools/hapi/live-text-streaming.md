---
title: HAPI 回答不即時顯示：各 agent 卡在哪一層與串流的 CPU 陷阱
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, streaming, live-text, partial-messages, cpu, throttle]
---

搜尋關鍵字：streaming、live text、逐字、一次全部出現、partial messages。

## 先分清是哪一層扣住文字

2026-12-22 讀上游 `main` 的結果，修正見 [#3042](https://github.com/tiann/hapi/issues/3042)；先查目前版本是否已合併。

- Claude remote：啟動沒加 `--include-partial-messages`，CLI 根本不吐部分文字。
- Codex：`appServerEventConverter.ts` 收到 delta 但只累積，完成才送。
- ACP 類（Cursor、Grok、Kimi、Copilot、agy、DSH、OpenCode v2）：1 秒計時器每收到一段就重設，連續輸出時反而一直不顯示。要用節流，不要用 debounce。
- Pi、OpenCode v1：有即時更新，但每次重存、重送全文，越長越浪費。

## 修好 HAPI 仍一次出現：可能是模型服務端

某個 ChatGPT 帳號不經 HAPI 直接測 5 個 Codex 模型，都等 14–24 秒，再於約 0.1 秒內送完；回應帶 `x-codex-safety-buffering-enabled: true`。同帳號的 GPT 經 Pi 也一樣。這層用戶端改不了。

驗證串流要記每個 delta 的到達時間；只比對最後內容相符會漏看這點。

## 網頁 CPU

- 設了每秒 10 次的節流 CPU 仍高：Markdown 元件預設的逐字動畫每秒重新解析約 40 次，繞過節流。
- hub 把同一段文字每次變長都當成新訊息，多出狀態廣播與已讀請求。只在開始與寫完各算一次。
- 文字長高的瞬間被誤判成「離開底部」，整個 session 列表重繪（8.8 秒的回答重繪 139 次，修後 3 次）。
- 三項修正（[#3045](https://github.com/tiann/hapi/pull/3045)，已合併）讓主執行緒忙碌由 86–88% 降到 21–36%；改成只送增量後約 9%，且不隨回答變長。

## 增量通道的設計要點

- 只送新增文字、只送給正在看的人、不寫資料庫。hub 記住每個連線收到哪裡，重連時分段補缺，避免整段重送塞爆連線；切段不要切開 emoji。
- Codex 可能先通知回合結束、後送完整內容；完整答案要能取代先存的半段。
- 代價：CLI 整個死掉時，寫到一半的文字會消失。審查 bot 會反覆要求存庫，這是刻意取捨。
- 手機 app 若仍靠舊的快照顯示即時內容，要先改 app 再拆舊做法。
