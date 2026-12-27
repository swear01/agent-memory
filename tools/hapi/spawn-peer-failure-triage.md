---
title: HAPI spawn-peer 失敗：HTTP 502、posix_spawn ENOENT、開錯 agent、重試開出兩個
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, spawn-peer, cursor, claude, worktree, remitId, retry, idempotency]
---

# HAPI spawn-peer 失敗

## 失敗症狀

- **`spawn_failed: HTTP 502`。** 原因看 runner log，常見的是 `Worktree creation failed: Path is not a Git repository`：`--session-type worktree` 的 `--dir` 必須是 git repo 本身。探測得到 401/404 時，先核對 CLI 實際連的 Hub URL 與版本。
- **`posix_spawn ENOENT`。** 分別查執行檔和該 session 的 cwd；曾是 cwd 已不存在，執行檔沒問題。
- **`active:false`，runner 卻反覆印 `not found without verified exit`。** 缺退出證據，重啟 runner 不會補。見 [退出查證](session-lifecycle-exit-confirmation.md)。
- `Codex startup is still unconfirmed` 見 [NFS 冷啟動](codex-nfs-cold-start.md)；`--message-file -` 卡住見 [stdin 卡住](command-hangs-on-stdin.md)。

## Gateway 回 502／504 後重試，開出兩個 session

Hub 可能已經建立 child。改 `spawnPeer` 時（它用 `validateStatus: () => true`，502 走一般 response 分支）：

- 只有 Hub 的結構化失敗（`type: error` 且有字串 `code`）能確定沒開成。其他錯誤、格式不完整的 success、remit ID 不符，都保留原請求的 `remitId`，用相同參數重試。
- 清理未確認時也保留原 ID，不要信任錯誤回應裡的另一個 ID。CLI 文字、JSON 與 MCP 錯誤都要給出這個 ID。
- 只有 mock 測試，沒有真實 gateway 的驗證。

## 指定 agent

- MCP `spawn_peer` 省略 `agent` 時用 hub 的 peerSpawnDefaults（Settings → General → Agents），沒設定就是 `claude`，不會沿用父 session 的 agent。從 Cursor session 派工要明確傳 `agent: "cursor"`，再用 `inspect_peer` 核對 `flavor`。
- 症狀：`flavor: claude`，第一則訊息是 `Failed to authenticate: OAuth session expired and could not be refreshed`，session 仍是 `active: true`，沒有工具呼叫。該機 `claude auth status` 是 `loggedIn: false` 就是 Claude 未登入。再 ping 不會換 agent，要新開。
- 省略 `permissionMode` 的後果見 [權限模式與卡住的核准](spawn-permission-mode-stuck.md)；Cursor 登入見 [Cursor 登入](cursor-login-nfs-shared-device-flow.md)。

## 用 worktree 分組

- 自己 `git worktree add` 再用 `--dir` 開 simple session，HAPI UI 會把每個 worktree 當成獨立專案。
- 改用 `hapi spawn-peer --dir <repo 主目錄> --session-type worktree ...`。HAPI 從目前的 HEAD 建 `<repo>-worktrees/<MMDD-xxxx>`、branch `hapi-<MMDD-xxxx>`，並記下 `worktree.basePath` 供 UI 分組；`inspect-peer` 不顯示這些。

## 之後

- `ping-peer` 送給忙碌的 session 會排隊；要立刻處理用 `--delivery-mode steer`。
- 封存不會殺掉 session 用 setsid 起的背景工作。收尾只處理自己開的 session，封存後讀回 lifecycle，指令見 [peer CLI 對照](peer-cli-0-35-command-changes.md)。
- 要換資料夾見 [換 session 資料夾](session-change-folder.md)。

私人細節：用 `qmd.sh --private` 搜尋「HAPI Runner 各機特例」。
