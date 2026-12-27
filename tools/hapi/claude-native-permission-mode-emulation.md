---
title: HAPI Claude 的權限模式沒生效：切回 Default 仍不詢問、本地 TUI 用了別的 mode
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, claude, permission-mode, yolo, bypassPermissions, acceptEdits, local, tui, pty]
---

# HAPI Claude 的權限模式沒生效

## Remote：從 Yolo 切回 Default，工具仍直接執行

- `acceptEdits` 切回 Default 也一樣，只是範圍限於編輯。
- 原因：`claudeRemote` 用第一輪的 mode 當 native `--permission-mode`。`runClaude.ts` 只在切換 `plan`／`auto` 時重啟；其餘模式靠 `canCallTool` 模擬，但 native bypass 不呼叫 `canCallTool`，HAPI 的檢查完全失效。
- 會中招：web 建立或 resume Yolo session、`hapi claude --yolo` 交接到 remote、Yolo 下因換 model/effort、`/clear`、`/compact` 而重啟。
- 修法：acceptEdits／bypassPermissions 一律以 native `default` 啟動；plan／auto 仍 native 傳遞。
- 驗證：切回 Default 後執行 `touch b`，應出現待核准的 `Bash` 請求。

## 本地 TUI：用 Claude 自己的預設 mode 開啟

- 症狀：`hapi claude --permission-mode X` 與終端機的 `hapi resume` 沒帶到 mode，之後 hook 又把 HAPI 的狀態覆寫掉。原因是 `claudeLocal.ts` 沒把 mode 轉成 CLI flag。
- 修法：傳 `--permission-mode <session mode>`；default 不傳，保留 settings.json 的 `defaultMode`。
- `--yolo` 只設 session mode，不再轉發 `--dangerously-skip-permissions`：這個 flag 會蓋過 `--permission-mode`（兩種順序都一樣），切回 Default 後重開仍是 bypass。
- 只驗證到 TUI 收到的 flag；「hook 不再蓋回去」沒有實測。

## Claude Code 2.1.302 的行為

- `--permission-mode bypassPermissions` 與 `--dangerously-skip-permissions` 等價，啟動後都能用 `set_permission_mode` 切到 default 再切回。
- 用 default 啟動的程序不能升級到 bypass：`Cannot set permission mode to bypassPermissions because the session was not launched with --dangerously-skip-permissions`。
- native bypass 下 Bash 不送 `can_use_tool`，但 `AskUserQuestion` 仍會送，所以 Yolo 下仍會問問題。
- Remote 的 `filterCatalogAffectingClaudeArgs` 會丟掉 `--dangerously-skip-permissions`。

## 用 PTY 實測 Claude TUI 的坑（沒有 tmux 時用 `script -qfc`）

- `cd` 要寫進 `script -qfc "cd <ws> && ..."` 裡，否則 TUI 會跑在錯的 workspace。
- 新目錄先跳 trust 畫面，預設是「No, exit」，要送 Down 再 Enter。選 Yes 會在 `~/.claude.json` 留下紀錄。
- bypass 確認畫面只觀察，不要選 accept，否則會寫入全域的 `bypassPermissionsModeAccepted`。
- 從 Claude Code session 裡啟動會繼承 `CLAUDECODE`、`CLAUDE_CODE_CHILD_SESSION` 等變數。
- 不要 `pkill -f <測試目錄名>`，會殺到自己的 shell；用 `/proc/<pid>/environ` 比對 `HAPI_HOME`。
