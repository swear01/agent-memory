---
title: Claude 桌面版 Code 分頁的 session 可見性與 child session 自動歸檔
scope: tools/claude-desktop
tool: Claude desktop app
machine: SwairM5
status: active
confidence: medium
created: 2026-10-25
updated: 2026-12-22
tags:
  - claude-desktop
  - remote-control
  - hapi
  - child-session
  - auto-archive
  - plugin
---

# Claude 桌面版 Code 分頁的 session 可見性與 child session 自動歸檔

## 可見範圍

- 桌面版 Code 分頁只管它自己跑的 session：本機、SSH、WSL（文件："Claude sees only the sessions the desktop app runs itself"），加上 cloud session。終端 CLI、VS Code、Agent SDK 起的 session 不會列進來。Claude Code 的 transcript 存在各機器自己的 `~/.claude/projects/<cwd>/<id>.jsonl`，沒有帳號層級的統一清單。
- 所以 HAPI 在遠端 Linux 機器上的 Claude session 不會出現在桌面版。HAPI 從 web 開的是 remote mode：`claude --print --input-format stream-json --output-format stream-json`（headless SDK 用法）。
- 桌面版 SSH session 是桌面版自己在遠端另開的新 session，不是 HAPI 的 session。
- `/desktop`、`claude --desktop --resume <id>` 只支援本機 macOS 與 x64 Windows，遠端 Linux 用不到。
- 桌面側欄實際行為未在 app 內實測。

## 想在 Claude 官方介面看到 HAPI session 的路

- Remote Control：`/rc`、`claude --remote-control`，或 user `~/.claude/settings.json` 設 `remoteControlAtStartup: true`。session 會出現在 claude.ai/code 與 Claude app。需要 claude.ai 訂閱登入（API key 不行）；`CLAUDE_CODE_DISABLE_NONESSENTIAL_TRAFFIC` 或 `DISABLE_GROWTHBOOK` 會讓它不可用。自動連線只對**互動式**行程生效，所以大概只有 HAPI local mode（TUI）會連上；`--print` 的 remote mode 未驗證。

## Child session

- 桌面版**有** parent/child：由 session 啟動的 session（例如 suggested task 的 **Start**）會在側欄列在「目前 session 底下」；session 管理工具裡看得到 `parentSessionId`、`startedBy`、`detached`。
- `start_session`（含 `user_asked`）一律開成 child，沒有直接開頂層的參數。使用者要「平行 session、不是子 session」時，開完立刻呼叫 `mcp__ccd_session_mgmt__detach_session` 移到頂層。這個操作沒有確認卡、不能撤回，detach 後 parent 也收不到它的回合通知。用 `get_session` 讀回 `detached` 確認。
- Claude Code 的 subagent（Agent/Task 工具）不是獨立 session，只顯示在對話裡的 Agent 卡片。
- HAPI（fork main 與 upstream）沒有 session 樹：`spawn_peer` 開出的 session 和 parent 平行列在「目錄 · 機器」群組下，metadata 不記 parent。上游最接近的是 tiann/hapi 一個開放中的 PR（heavygee 提出），只在 remit 訊息裡蓋一個 Parent 連結。
- 決定（使用者）：HAPI 不做 parent/child session 樹。HAPI 對應的是 Claude Code CLI，CLI 本身沒有 child session，只有桌面版有；做了太激進。除非 Claude Code CLI 加上這個功能，否則不要再提。

## 自動歸檔：只給已綁定 PR 的 child 開啟監看

- Desktop 全域 `auto_archive_on_pr_close` 不能依 parent/child 加條件。只要 child 時維持全域關閉，查 `get_session("self")` 的 `parentSessionId` 和 `detached`；不用對主 session 設同一規則。Child 可能被 detach，不能永久快取 child=true，也不能把讀取失敗快取為「不是 child」。
- 只對已綁定且仍 open 的 PR，用 per-session `ccd_pr` 的 `set_monitor({auto_archive_on_close:true})`；用 `get_status` 讀回 `monitor.auto_archive_on_close`，最後驗實際 archived。App 監看的是 PR 合併或關閉，因此實際包含兩者。PR 關閉後再設會被拒絕。設定已持久化後無需讓 session 常駐等待事件。
- `gh pr create`／`git push` tool.call hook 可能早於 App 判讀輸出及建立 binding；當時改在回合結束查。若同一 session 之後綁新 PR，需分開讀回。
- 在 Mac 歷史版，auto 模式拒絕 plugin 自行呼叫，log 為 `classifier gave no verdict ... the request that produced this action did not ask for one`。加 `permissions.allow` 未解；不要重試已被拒的動作。部署過「由 agent 在明確需要時呼叫」的版本；真實 auto child PR 尚未有端到端驗證。查 `main*.log` 的 `permissionMode ... effective=`，以及 `Session <id> auto-archive on PR close set to true`，勿把 plugin tests 當成已歸檔。
- 來源在 transfer_MAC `stow/agents/.agents/claude-plugins/mods/child-auto-archive`。`claude plugin validate` 要求接收 `$` 的 helper 是檔案頂層 function，放 `register` closure 會載入失敗；在 register 重設模組層狀態。Session dev-mod 僅熱載入當次，folder marketplace 和 user scope 是不同發佈入口。
