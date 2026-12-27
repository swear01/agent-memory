---
title: "找回舊的 agent 對話紀錄；清點與收尾大量 agent session"
scope: global/workflows
status: active
updated: 2026-12-28
---

# 清點與收尾大量 agent session

- `~/.claude/projects/` 下的目錄名以 `-` 開頭，shell 迴圈要用 `./*`，`du` 用 `du -sh --`。
- Codex 封存的對話在 `~/.codex/archived_sessions/`，不在 `sessions/` 裡。
- Pi 的對話在 `~/.pi/agent/sessions/`。其他 agent 的位置見 [skill 用量盤點](../../tools/skillshare/skill-usage-audit.md)。
- **清單全部封存了，卻還有沒列入的聊天。** 派工紀錄只涵蓋登記過的 session。從成功的 spawn 回執記下 parent、child 與任務，失敗後重開的也各自登記。掃描 agent 的本機紀錄可補找孫 session；回報時寫明涵蓋日期、來源和掃不到的種類。
- **Runner 還在線，但看起來沒有在思考。** 分開查 session 生命週期、當輪結果與它擁有的背景程序；保存交接內容並驗收產物後再封存。
- **移除 worktree 前**，核對每個 parent 和 child session 的 cwd。若 cwd 早已消失，用終止證據與程序檢查收尾，不必重建目錄。
- **同一個錯誤在全文搜尋出現很多筆。** 先折疊共享檔案系統上的同一份來源；引用、重試和先前的檢索輸出都會命中，筆數不等於發生次數。
- **想在多台機器間同步 agent 的本機資料庫。** Codex、OpenCode、Cursor 的可寫 runtime state 留在各機本地，共用位置只作 seed。要跨機調查，另建可丟棄的 SQLite FTS5 索引。

私人細節：用 `qmd.sh --private` 搜尋「agent session 偏好」。
