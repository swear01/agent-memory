---
title: Claude 背景任務計數一直是 0：改用 background_tasks_changed snapshot
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, claude-code, sdk, background-tasks]
---

# Claude 背景任務計數一直是 0

在包裝 Claude Code SDK 的程式（例如 HAPI）顯示背景任務數時適用。Claude Code 2.1.302 觀察。

## Claude Code 端

- 用 `system/background_tasks_changed`。它是完整的 tasks snapshot，最後一個任務結束時會送空清單，計數直接從清單推導。
- `task_started`／`task_notification` 也可能屬於前景 Bash，不能拿來計數。
- local PTY 模式的 JSONL 沒有對應的 snapshot。
- 從訊息文字判斷背景任務時，只匹配「Command running in background with ID: X」或「moved to the background (ID: X)」，找不到再退回 description。一般指令輸出也可能帶 ID。snapshot 的 description 不保證是完整指令。

## HAPI 端

- 路徑是 SDK → `sdkToLogConverter` → `OutgoingMessageQueue` → hub session handlers。Queue 一般只轉發 `isClaudeChatVisibleMessage`，這類 system subtype 要特別放行。
- 新增 SSE `SessionPatch` key 時，同步更新 Android `SessionPatches.KNOWN_KEYS` 和 iOS `CodingKeys`／`rejectUnknownKeys`。否則 strict patch 整包被拒，改走 REST；full Session reader 則會忽略未知欄位。
- 相關上游修正：[#2102](https://github.com/tiann/hapi/pull/2102)、[#2177](https://github.com/tiann/hapi/pull/2177)。先確認執行中的版本是否包含。

私人細節：用 `qmd.sh --private` 搜尋「HAPI 取捨與畫面決定」。
