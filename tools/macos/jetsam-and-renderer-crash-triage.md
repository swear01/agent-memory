---
title: "Mac 分頁當掉或 Electron 黑屏：比對 renderer 啟動時間；每日 JetsamEvent 多為良性"
scope: tools/macos
status: active
created: 2026-11-30
updated: 2026-12-28
tags: [macOS, jetsam, memory, Chromium, Electron, renderer, Godot, subagents]
---

- `~/Library/Logs/DiagnosticReports/Retired/JetsamEvent-*.ips` 幾乎每天都會有一份。zsh 下 glob 不到這些檔案，要用 `find`。被殺的若是 `generativeexperiencesd`、`knowledgeconstructiond`、`ScreenTimeSettingsAgent` 這類 15–28 MB 的系統 daemon，且 reason 是 `per-process-limit`，不用追。reason 是 `vm-pageshortage` 之類的系統級原因，或 `memoryPages.free` 降到約 200 MB 以下，才是真的不足。
- **分頁當掉或多個 App 同時黑屏，沒有 crash dump。** 用 `ps -axo pid,lstart,command | grep type=renderer` 比對各 App renderer 的啟動時間。曾觀察到四個 App 的 renderer 在同一秒一起重啟、GPU 程序卻沒有重啟，同時約 8 個背景 subagent 正並行跑 Godot 測試，其中幾個開了視窗，負載曾到 9。因果未證實，但先懷疑並行的 Godot／GPU 負載；預設 `--headless`，開視窗的限 1–2 個。
- **Antigravity 黑屏，Force Reload 沒反應。** `kill` 它的 `--type=gpu-process`，Electron 會自動重開，編輯內容不受影響。System Events 列不出任何視窗時，表示視窗已經不在，要 Cmd+Q 結束再重開。
