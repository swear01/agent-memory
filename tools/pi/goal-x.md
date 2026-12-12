---
title: Pi Goal X 精簡工具與驗收續跑
scope: tools/pi
status: active
updated: 2026-12-12
tags: [pi, pi-goal-x, fleet, goal]
---

使用者要設定單一目標，達標前自動續跑。Pi 1.10.0 使用 `npm:pi-goal-x@0.36.1`，還原來源見 [transfer_MAC #124](https://github.com/swear01/transfer_MAC/pull/124)。`/goal-direct <目標>` 直接啟動，`/goal` 先討論草案，`/goal-status`、`/goal-pause`、`/goal-resume` 管理進度。

- 全域 `~/.pi/agent/pi-goal-x-settings.json` 設 `{"disableTasks":true}`，專案的 `.pi/pi-goal-x-settings.json` 可以覆寫。保留完成條件和獨立審查。模型可見五個工具：`get_goal`、`create_goal`、`update_goal`、`goal_questionnaire`、`propose_goal_draft`。驗證用新程序啟動後的 `pi.getActiveTools()` 或模型請求，`getAllTools()` 仍可能含已停用的兩個任務工具。
- 客觀驗收可在直接目標另起一行寫 `` Verification contract: tests pass. Verify command: `npm test` ``（命令用反引號包住）。只放已確認可執行的指令。隔離的本機模擬模型送出完成要求後，測試指令回傳 1，下一輪收到修正要求。此測試涵蓋拒絕結案與重送，未測真實模型判斷或費用。
- 自動續跑使用短 checkpoint。比較成本時要包含工具定義、歷史、快取和審查模型。預設自動輪數未設上限，連續無工具呼叫會受 `maxIdleTurns` 限制。

## Fleet 一致性

八台使用同一份五個 npm 擴充版本（見 transfer_MAC 的 Pi settings snapshot）。使用者接受 swop 安裝 `@aliou/pi-processes@0.14.0` 後沒有 `process` 功能。上游在 Windows 主動停用此工具，驗證時看 `pi list` 與 Goal 工具清單，保留官方套件。啟動事件當下可能仍看到七個 Goal 工具，等啟動完成後再讀取。
