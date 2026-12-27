---
title: "Claude 桌面版 Code 分頁的 session 可見性、child session 與 PR 關閉後自動歸檔"
scope: tools/claude-desktop
status: active
updated: 2026-12-28
tags: [claude-desktop, remote-control, child-session, auto-archive, plugin]
---

# Claude 桌面版 Code 分頁的 session 可見性、child session 與 PR 關閉後自動歸檔

## 可見範圍

- 終端 CLI、VS Code、Agent SDK 起的 session 不會列在 Code 分頁，要用 Remote Control。桌面側欄的實際行為未在 app 內實測。
- 桌面版的 SSH session 是在遠端另開的新 session，不會接上那台已在跑的 session。
- `/desktop`、`claude --desktop --resume <id>` 只支援本機 macOS 與 x64 Windows。
- 每次自動開 Remote Control：user settings 的 `remoteControlAtStartup: true`，只對互動式行程生效，`--print` 未驗證。需要 claude.ai 訂閱登入，API key 不行；`CLAUDE_CODE_DISABLE_NONESSENTIAL_TRAFFIC` 或 `DISABLE_GROWTHBOOK` 會讓 Remote Control 不可用。

## Child session

- 由 session 啟動的 session 會列在它底下；session 工具看得到 `parentSessionId`、`startedBy`、`detached`。
- `start_session` 一律開成 child，沒有直接開頂層的參數。要平行的頂層 session，開完呼叫 `mcp__ccd_session_mgmt__detach_session`，再用 `get_session` 讀回 `detached`。這個操作不能撤回，之後 parent 收不到它的回合通知。
- 開不了 child、封存失敗、訊息沒送達，見 [協調多個 session](multi-session-coordination.md)。

## PR 關閉後自動歸檔，但只限 child

- 全域 `auto_archive_on_pr_close` 不分 parent/child。只要 child 時全域保持關閉，每次用 `get_session("self")` 查 `parentSessionId` 和 `detached`。Child 可能被 detach，不要永久快取；讀取失敗也不等於「不是 child」。
- 對已綁定且仍 open 的 PR 呼叫 `ccd_pr` 的 `set_monitor({auto_archive_on_close:true})`，用 `get_status` 讀回。合併和關閉都會觸發；PR 關閉後才設會被拒絕。設定會持久化，session 不必常駐。
- `gh pr create`／`git push` 的 tool.call hook 可能早於 App 建立 binding，改在回合結束時查。
- 某版的 auto 模式會拒絕 plugin 自行呼叫，log 為 `classifier gave no verdict ... the request that produced this action did not ask for one`，加 `permissions.allow` 無效。不要重試被拒的動作，改由 agent 在任務明確需要時呼叫。
- 看 `main*.log` 的 `Session <id> auto-archive on PR close set to true`，最後以 session 真的歸檔為準。

## Plugin hook 載入失敗

`claude plugin validate` 要求接收 `$` 的 helper 是檔案頂層 function，放在 `register` closure 裡會載入失敗。模組層狀態在 `register` 裡重設。

私人細節：用 qmd.sh --private 搜尋「Claude 桌面版設定偏好」
