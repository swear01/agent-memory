---
title: Codex 長期 goal 只是輪詢也會大量耗用額度
scope: tools/codex
status: active
updated: 2026-12-28
tags: [codex, goal, polling, sleep, quota, subagent]
---

每次醒來都重送整份 context，即使幾乎全命中快取仍消耗帳戶用量。實例：只等背景複製的 goal，一天續跑 476 輪，帳戶用量增加約 48 個百分點（帳戶共用，不全是它）。

## 請求從哪裡來

- 內建 `sleep` 一次最多 60 秒，每次醒來重送 260–450K 的 context。沒用 `create_goal` 的 session 也會這樣。子代理傳訊會打斷 sleep（`Sleep interrupted by new input`），請求更多。
- `yield_time_ms` 太短（250–1000）時，2 秒的指令會拆成 `exec` → `wait` → `write_stdin`，每段各是一次請求。
- auto-compact 上限越高，每次重送越多。
- 執行中的 session 沿用舊的模型、hook 與設定，改完設定後要重開。

## 等待方式

- 長工作交給外部 supervisor，到終態再喚醒同一 session：`hapi job run <session> <key> --detach --wake-on-terminal --wake-prompt "…" -- <cmd>`。hook 無法喚醒閒置的 thread，不能代替它。
- 主控派工後讓 worker 自己等長命令，完成才通知一次；只有逾期、失聯或投遞失敗才查進度。
- 一次性工作做到終點就停，不要改成日後的週期排程。
- 只剩等外部條件時，把 goal 標成 blocked 會停止自動續跑，背景程序不受影響；但 peer 訊息仍會開新的一輪。
- `cannot create a new goal because this thread has an unfinished goal`：不要為了換目標把舊的假標成完成。舊目標設為暫停，新方向寫進專案狀態檔與排程指示。
- 排程指示寫滿禁止事項，曾讓心跳連續多輪只回報「同一故障，未重啟」。寫成「檢查是否停住 → 查根因 → 修復 → 從斷點續跑，正常時不通知」。

## 量測調整有沒有效

- **看全部 session 的合計，含子代理和自動審查。** 只叫主控少巡查時，主控呼叫少了 61%，合計只少 7%，因為 worker 自己開的子代理補了上來。派工時也限制 worker 開子代理（效果未驗證）。
- 用 rollout 的 `response_id` 去重計數，用 `turn_id` 對到觸發原因。統計要看 `exec` 的細項，不能只數 sleep。

私人細節：私人庫 `tools/codex/personal-setup-and-preferences.md`
