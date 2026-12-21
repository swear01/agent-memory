---
title: HAPI remit 結果必須依 native terminal outcome 判定
scope: tools/hapi
status: active
updated: 2026-12-22
---

先區分 HAPI session 暫時閒置、某次 remit 已終止、任務交付已完成。新版用 `hapi inspect-peer` 或該版本支援的查詢。[peer CLI 版本表](peer-cli-0-35-command-changes.md)

- **`thinking=false` 或 `ready`。** 核對所要訊息的 native terminal outcome。Heartbeat 過期、abort、native error 會讓 UI 閒置，有些 launcher 失敗後也會送 ready。PR 等待與外部背景工作還要讀回 PR、測試或產物。
- **排隊與訊息邊界。** 同批 `MessageQueue2` 的 consumed local IDs 共用 `invokedAt`，超過這批的已消費普通訊息才是後一個邊界。未 invoked 的 queue row 和同輪的 `steered` 訊息不截斷原 remit。Hub schema v27 用 `messages-consumed.steered` 保存是否接受，晚到的 steer ACK 補欄位並保留第一次 `invokedAt`；普通 ACK 保留既有旗標。
- **各 runtime 的終止事件。** 保留 ACP `stopReason`、Claude result `subtype/is_error`。ACP prompt 拒絕經 finally 排空輸出後發 error；Cursor 和 Codex 先排除重試或 stale turn。Pi 等整個 agent settlement，`turn_end` 可能只是內部的工具迴圈。AGY 等 child close 與 send queue 排空；原生輸出證明已接收時，consumed ACK 要早於該回答。
- **Pi snapshot 與用量警告。** `streamSnapshot: true` 按 nested `data.id` 在整個分頁視窗保留最新文字與第一次位置。普通訊息照常保留。用量上限會留下 `lifecycleState=running`、`thinking=false` 和用量警告。額度重置後查原工作樹與背景副作用，續跑同一個 session 並讀回新的 remit；有多個 worker 時逐一核對。
- **只擷取到 user 文字或流程中斷。** 分別確認 Hub 已保存的訊息、runner 本機狀態與真正產物。技能 canonical 比對失敗是獨立的啟動錯誤。若原工作會寫外部文件，先讀回已有內容再考慮重試。

## Native turn 結果與模型核對

- `inspect-peer` 的 active、thinking、lifecycle 和底層 turn 結果是分開的。session 仍在線且摘要有文字，Codex 當輪仍可能已被中止。用該 turn 的原始 `event_msg/task_complete`、`error.codex_error_info`、程序與產物確認實際結果。
- 模型與 effort 讀同一 turn 的 `turn_context`。全域設定與 worker 自述都不足以證明那一輪用的模型（曾出現自述 Sol/high，實際兩輪都是 Luna/medium）。
- 保留現有事件和產物，釐清合法工作範圍，必要時走 provider 的誤判處理。不要自動重試或換 provider 繞過。
- Coordinator 明確交代 worker 直接執行時，核對負責人、產物與驗證。被阻塞時記下恢復條件；worker 已完成且交接後，依 session 規則封存。記憶、Git 同步與 QMD 回讀各自驗證，見 [共享記憶流程](../../global/workflows/shared-memory.md)。
- 背景工作收到 Jobs 的 HTTP 404 時，先核對 live Hub／CLI 的支援。已驗證 0.29.0.6 維護版曾移除 CLI/API Jobs 但保留 legacy schema；舊二進位和資料列仍可能存在。依現行支援決定操作，不用假 heartbeat 充當 attached job。

新 session 的核准模式見 [目前使用者偏好](session-permission-preference.md)。
