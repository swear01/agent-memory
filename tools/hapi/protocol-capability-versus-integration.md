---
title: "原生協定有方法不等於 HAPI 已接通"
scope: tools/hapi
status: active
updated: 2026-12-22
---

# 原生協定有方法不等於 HAPI 已接通

用安裝版產生的 app-server TypeScript 定義看到 turn/steer，並不代表 HAPI 的 Codex 路徑已接通；搜尋當時的 HAPI Codex 路徑也未找到接入。協定能力與整合缺口要分開判斷。

用指定版本的生成定義核對 schema，再沿整合呼叫、進行中 turn 身份、拒絕與競爭條件驗證 runtime。沒有字串命中只是限定搜尋範圍的證據，不能當所有版本永遠沒有；自動 fallback 也不能造成重送。沒有 PoC 或實際 steer 成功的證據，當時的欄位也不作現行 API 保證。

## ACP 標題、usage 與 steering 回報

- ACP title 事件分開核對官方 schema、各已安裝 client 的實作與原始事件。某次沒有 title event 或未安裝 client，只能記為未證實。是否加入 fallback 依任務授權；使用者曾要求只查官方資料、不加 fallback。
- Usage 順著原始 client 事件、轉換、保存與報表逐段驗證。只找到通用 receiver 不能說每個 client 都會送，沒有原始事件也不能指認特定 client 已修好。
- 搜到 binary 的 steer 字串不證明 SDK 可觸發，鄰近 stream-json 找不到也不證明只限 TUI。先查對外 schema 與實際 callback，保留未完成 runtime 驗證的界線。

Grok Build unified CLI 的 ACP 啟動相容性見 [grok-unified-cli-acp-compat.md](grok-unified-cli-acp-compat.md)。
