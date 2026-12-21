---
title: HAPI spawn-peer 失敗分流與參數陷阱
scope: tools/hapi
status: active
created: 2026-11-18
updated: 2026-12-22
tags:
  - hapi
  - spawn-peer
  - cursor
  - claude
  - worktree
---

## 失敗症狀

- **`spawn_failed: HTTP 502`。** 先對齊 runner log 的時間與 session ID。已重現 `Worktree creation failed: Path is not a Git repository` 時，`--session-type worktree --dir` 必須指到 git repo。單看 502 不能定位 Hub、relay 或 runner。碰到探測 401/404，先核對 CLI 實際連的 Hub URL 與 API 版本。
- **`posix_spawn ENOENT`。** 分別查 launcher 可執行檔和該 session 的 cwd。歷史案例中 `git` 可執行，但 session cwd 已不存在。以 exact runner／cwd 核對，其他路徑執行成功不能代替。
- **0.30.7.2／.3 維護版回 `Existing HAPI session has no Codex thread binding`。** 遇到 502 或 pre-exec cleanup 問題時，仍先核對版本、row identity、驗證過的退出與 child 是否實際啟動，不能照過期版本流程套用。
- **Session 顯示 `active:false`，runner 卻反覆印 `not found without verified exit`。** 這表示缺退出證據。先查所有重複 ID，並核對 PID、start time、runner 記錄與實際存活證據。查大目錄用 `du` 或 `os.scandir`，避免列出數百萬條。
- 重啟 runner 本身不會補退出證據。歷史修復是在證明特定舊程序已退出、並備份 state 後，補其 verified-exit tombstone，再用保留 child 的 supervisor 設定重載。程序身份或退出有疑問時保留原 state，見[退出查證](session-lifecycle-exit-confirmation.md)與[監督程序操作](supervisor-safe-operations.md)。
- **Runner 在線，但 Codex child 立即 exit 1。** 沿 child 實際 launcher 收 stderr、cwd 和權限，分別報告 runner liveness 與該 session 可用性。根因不明時，重啟不是驗證。
- 測試收尾只處理自己建立且已交接的 session。Archive 完要讀回 lifecycle；刪除另看授權。清工作樹前查 Session CWD、dirty 狀態及 branch 歸屬，留下未驗證或有工作中的樹。0.35 請用 [peer CLI 對照與 archive 工具](peer-cli-0-35-command-changes.md)。

## 指定 agent

- `spawn_peer` 省略 `agent` 時，依 hub 的 peerSpawnDefaults（Settings → General → Agents）解析；沒有設定就用 stock `claude`。父 session 的 flavor 不會被抄過去。父 session 是 Cursor 時，省略 `agent` 就會開 Claude。
- `hapi-session-control` 寫「新 session 用這個 session 的 agent；只有使用者要求不同 agent 時才傳 `agent`」。把後句讀成「不要傳 agent」會開錯 flavor。父 session 的 flavor 與 hub 預設不同時，要明確傳 `agent`。
- 從 Cursor session 派工時，`spawn_peer` 傳 `agent: "cursor"`，spawn 之後用 `inspect_peer` 核對 `flavor`。
- 症狀：`inspect_peer` 顯示 `flavor: claude`，每個 session 的第一則 agent 訊息都是 `Failed to authenticate: OAuth session expired and could not be refreshed`，session 仍是 `active: true`、`lifecycle: running`，沒有工具呼叫或 git 動作。同機 `claude auth status` 若是 `loggedIn: false`、`authMethod: none`，就是 Claude 未登入。先跑 `claude auth status`；同一批 Claude session 再 ping 不會換 flavor。使用者要改用 Cursor 時，新開 session 並帶 `agent: "cursor"`。
- Claude 重新登入之後，省略 `agent` 仍會開 Claude，只是不再卡在這句 OAuth 錯誤。
- 這條只適用 HAPI 的 MCP `spawn_peer`。權限模式的後果見 `session-permission-preference.md`；Cursor 自己的登入見 `cursor-login-nfs-shared-device-flow.md`；oracle 的 Cursor 認證與 mazu 那四台分開。

權限模式是另一條軸：省略 `permissionMode` 的後果見 `session-permission-preference.md`。

## 用 worktree 分組

- 自己 `git worktree add` 到 `~/.agent-worktrees/<repo>/<ws>`，再用 `--dir` 指向它開 simple session，HAPI UI 會把每個 worktree 當成獨立專案，不會歸在 repo 底下。
- 做法：`hapi spawn-peer --dir <repo 主目錄> --session-type worktree ...`。HAPI 會從 repo 目前的 HEAD 建 `<repo>-worktrees/<MMDD-xxxx>`、branch `hapi-<MMDD-xxxx>`，並在 metadata 記 `worktree.basePath`，UI 依此分組；`inspect-peer` 不顯示 worktree metadata。使用者要求分組時，這個規則優先於「worktree 放在 ~/.agent-worktrees」。
- `--dir` 必須是 git repo 本身。指到非 repo 目錄（例如 `~/Documents`）時 runner 會拒絕，但 CLI 只回 `spawn_failed: HTTP 502`，真正原因在 runner log 的 `Worktree creation failed: Path is not a Git repository`。
- `spawn-peer --message-file -` 前面不要加 `unbuffer`：stdin 會被換成 tty，指令一直卡住。改用檔案並加上 `</dev/null`。
- `ping-peer` 送給正在跑的 session 時，訊息會排隊等目前這輪結束；要立刻處理，0.35 用 `ping-peer --delivery-mode steer`。
- archive 不會殺掉 session 用 setsid 起的背景工作。改用 Hub API archive 驗證，見 [peer CLI 對照](peer-cli-0-35-command-changes.md)。
- 跑中的 session 不能改目錄；要搬就請它 commit、寫交接筆記，封存後再開新的。
