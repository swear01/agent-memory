---
title: "Pi Goal X：單一目標自動續跑與驗收"
scope: tools/pi
status: active
updated: 2026-12-28
tags: [pi, pi-goal-x, goal, verification]
---

# Pi Goal X：單一目標自動續跑與驗收

Pi 1.10.0 加 `npm:pi-goal-x@0.36.1`。`/goal-direct <目標>` 直接啟動，`/goal` 先討論草案，`/goal-status`、`/goal-pause`、`/goal-resume` 管理進度。

- 只要單一目標時，在全域 `~/.pi/agent/pi-goal-x-settings.json` 設 `{"disableTasks":true}`，專案的 `.pi/pi-goal-x-settings.json` 可覆寫。之後模型可見五個工具：`get_goal`、`create_goal`、`update_goal`、`goal_questionnaire`、`propose_goal_draft`。
- 驗證用新程序，等啟動完成後看 `pi.getActiveTools()` 或模型請求。`getAllTools()` 仍可能含已停用的兩個任務工具，啟動事件當下也可能還看到七個。
- 客觀驗收：在直接目標另起一行寫 `` Verification contract: tests pass. Verify command: `npm test` ``（命令用反引號包住），只放已確認可執行的指令。用模擬模型測過：指令回傳 1 時拒絕結案，下一輪收到修正要求。真實模型的判斷與費用未測。
- 自動輪數預設沒有上限，連續無工具呼叫才受 `maxIdleTurns` 限制。比較成本要算進工具定義、歷史、快取和審查模型。
- `@aliou/pi-processes@0.14.0` 在 Windows 主動停用，裝了也沒有 `process` 工具，不是安裝失敗。

私人細節：用 qmd.sh --private 搜尋「Pi 擴充部署 bash timeout」
