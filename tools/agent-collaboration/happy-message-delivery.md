---
title: Slopus Happy 忙碌時送出的訊息何時被 agent 讀到
scope: tools/agent-collaboration
status: active
updated: 2026-12-28
tags: [happy, steer, queue, ios, claude-code, codex]
---

# Slopus Happy 的執行中訊息交付

一般概念與 HAPI 見 [執行中訊息交付](mid-turn-message-delivery.md)。

- 相關 commit：[e46a907d](https://github.com/slopus/happy/commit/e46a907d269ac87e3c1836e9ff1f9f48e87cbc01)。
- Happy CLI 的 Claude remote 在 `result` 後才拉下一筆，Codex wrapper 也未接 `turn/steer`。手機忙碌時送出的 follow-up 預設排到下一輪。[Claude remote](https://github.com/slopus/happy/blob/4a21b91e451044970e4a731220af2beb69bbd024/packages/happy-cli/src/claude/claudeRemote.ts#L337-L374) [Codex app-server client](https://github.com/slopus/happy/blob/4a21b91e451044970e4a731220af2beb69bbd024/packages/happy-cli/src/codex/codexAppServerClient.ts#L1126-L1192)
- 原生 iOS 的送出先進裝置 outbox；Hub 收件後儲存、發出更新並回覆 HTTP。具備 receipt capability 的 session，iOS encoder 也會送 `expectsAcceptance`、`queuedWhileBusy`。[iOS outbox](https://github.com/slopus/happy/blob/4a21b91e451044970e4a731220af2beb69bbd024/packages/happy-ios/Sources/HappyCore/Chat/Sending/OutboxSender.swift#L104-L116) [iOS metadata](https://github.com/slopus/happy/blob/4a21b91e451044970e4a731220af2beb69bbd024/packages/happy-ios/Sources/HappyCore/Chat/Sending/UserMessageEncoder.swift#L37-L67) [Hub v3 收件](https://github.com/slopus/happy/blob/4a21b91e451044970e4a731220af2beb69bbd024/packages/happy-server/sources/app/api/routes/v3SessionRoutes.ts#L181-L238)
- Happy Agent daemon 的遠端 follow-up 走 Steer。若要在同一選單放兩種方式，應依 session 類型、capability 和缺省值決定送出方式。
- Legacy CLI 的 Steer 提案（[#1868](https://github.com/slopus/happy/pull/1868)）與新版 Agent 的 [#1910](https://github.com/slopus/happy/pull/1910)、[happy-agent#57](https://github.com/slopus/happy-agent/pull/57) 在 2026-11-27 均未合併，查證時先確認現況。舊 React Native app 路徑已從 main 移除，行動端以原生 iOS、Android 為準。[上游討論 #1867](https://github.com/slopus/happy/issues/1867)
- iOS 只顯示收件、沒有顯示執行時，先用原訊息 ID 查排隊或開始狀態。[#2088](https://github.com/slopus/happy/issues/2088)
