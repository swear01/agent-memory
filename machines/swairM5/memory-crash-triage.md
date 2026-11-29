---
title: swairM5 「記憶體 bug」排查：JetsamEvent 多為良性，看 renderer 啟動時間
scope: machines/swairM5
machine: swairM5
status: active
created: 2026-11-30
updated: 2026-11-30
tags: [macOS, jetsam, memory, Chromium, Electron, renderer, Godot, subagents]
---

# swairM5 「記憶體 bug」排查

使用者說「常有記憶體 bug」時，不要只看當下的 `memory_pressure`。等到查的時候高峰通常已經過了，例如 2026-11-30 查時空閒 72%、swap 只用 0.6 GB。

## 每天的 JetsamEvent 多為良性

`~/Library/Logs/DiagnosticReports/Retired/JetsamEvent-*.ips` 幾乎每天都會有一份。zsh 下 glob 不到這些檔案，要用 `find`。解析 JSON 時看 `processes[].reason`：

- 被殺的是 `generativeexperiencesd`、`knowledgeconstructiond`、`ScreenTimeSettingsAgent` 這類 15–28 MB 的系統 daemon，而且 reason 是 `per-process-limit`：這是 daemon 超過自己的記憶體上限，跟系統記憶體不足無關，不用追。
- 要等 reason 出現 `vm-pageshortage` 之類的系統級原因，或 `memoryPages.free` 降到約 200 MB 以下，才是真的記憶體不足。

## 分頁當掉或黑屏：比對 renderer 啟動時間

Brave 分頁當掉、Antigravity／Claude／Codex 黑屏時，Chromium 和 Electron 常常不留 crash dump，`log show` 在那幾秒也可能是空的。

可以用 `ps -axo pid,lstart,command | grep type=renderer` 比對各 App renderer 的啟動時間。

2026-11-30 02:03:56，四個 App 的 renderer 在同一秒一起重啟，但 GPU 程序都沒有重啟。同一時間，Ascend 約有 8 個背景 subagent 正在並行跑 Godot 測試，其中幾個開了有視窗的 Godot（透過 `launch.sh`），負載到 9。

因果還沒證實，但這種情況應先懷疑並行的 Godot／GPU 負載。

**做法**：讓 subagent 預設用 `--headless` 跑測試，同時開視窗跑 Godot 的限 1–2 個。

## Antigravity 黑屏的處理

Force Reload 沒反應時，可以 `kill` 它的 `--type=gpu-process`，Electron 會自動重開，編輯內容不受影響。

如果 System Events 列不出 Antigravity 的任何視窗，表示視窗已經不在了，要 Cmd+Q 結束再重開。
