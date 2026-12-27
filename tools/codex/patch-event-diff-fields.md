---
title: Codex 檔案修改事件的 diff 欄位：update 是 hunk，add／delete 是檔案原文
scope: tools/codex
status: active
updated: 2026-12-28
tags: [codex, app-server, fileChange, unified_diff, renderer]
---

由本機事件歷史核對（2026-11-27）：

- `fileChange.changes[]` 的 `kind` 是 update 時，`diff` 是該檔的 hunk；是 add 或 delete 時，同名欄位放的是**檔案原文**，不能當 hunk 上色。
- 舊紀錄的 `changes` 不是陣列，而是以路徑為鍵的物件 `changes[path].unified_diff`，兩種都要支援。
- `turn/diff/updated` 是整個 turn 的累積 diff，和逐檔的 patch 混在一起會重複顯示。
- 同一個 patch 可以有兩筆相同路徑，要保留原始順序；審查 bot 曾建議用路徑當 key，不要照做。
