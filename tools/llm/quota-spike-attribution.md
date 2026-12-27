---
title: 訂閱額度突然漲很快：找出是哪個 session、哪台機器用掉的
scope: tools/llm
status: active
updated: 2026-12-28
tags: [quota, usage, subscription, claude-code, codex, headless, subagent]
---

只看本機、只看主 session 或只掃 `~/.claude/projects` 會找錯對象。實例：本機排名第一的工作只占 7.6%，真正的大宗是遠端一個主 agent 加 10 個子 agent；另一次約 85% 來自在隔離環境跑的實驗，紀錄不在預設資料夾。

1. 列出共用同一帳號的所有機器，再列各機正在跑的 agent 程序，包含 headless、容器和沙箱，找出它們各自的 `HOME` 或設定目錄。各家欄位與去重見 [從本機紀錄統計用量](token-usage-by-agent.md)。
2. Codex 的 `token_count` 裡 `rate_limits.used_percent` 是帳號層級的讀數；它上升而本機沒有活動，表示用量在別處。
3. **檢查加總**：token 先依官方 API 價格加權（快取讀取、寫入、輸入、輸出分開）。各來源換算出的百分比要接近實際漲幅，差很多就代表漏了來源。讀不到的機器明寫沒有算進去。原始 token 比例不等於額度扣款比例。

## 找到之後怎麼省

多輪探索時，久置又很長的子 agent 重新載入最貴，改開新 thread，交接目標、最佳結果、已試方向、產物路徑和驗證指令。每輪只喚醒有增益或有新假設的方向，不要全部叫醒。只在輪詢的 session 見 [Codex goal 輪詢](../codex/goal-polling-usage.md)。
