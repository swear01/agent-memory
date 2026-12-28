---
title: 在正式 HAPI runner 旁邊開手動測試環境，與測試 hub 的假故障
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, test, isolation, HAPI_HOME, CLI_API_TOKEN, pwa]
---

# 在正式 HAPI runner 旁邊開手動測試環境

hub 和 runner 用獨立的 `HAPI_HOME`、port 與 token，不碰 `~/.hapi`。跑自動測試時的隔離見 [測試隔離](parallel-test-tmpdir.md)。

- `source env` 沒配 `set -a` 時變數不會進子行程，hub 會用到正式的 `~/.hapi`。
- 啟動後核對 repo 路徑與分支；啟動腳本寫死主 checkout 的路徑時，開出來的不是 worktree 的版本。
- 啟動腳本最後打一次 machine 級 RPC（如 `paths/exists`）才算就緒。
- 測 Codex 的核准流程不必用額度：給 runner 獨立的 `CODEX_HOME`，`config.toml` 的 model provider 指到本機的假 Responses API，由它固定回傳一個 `exec_command` 呼叫。跑的仍是真的 Codex，會真的詢問、拒絕或執行。

## 測試 hub 的假故障

- `Mini App is not built`（503）：hub 啟動時沒有 web 產物，之後 build 完仍會一直回 503。先 build web，再重啟 hub。
- `No machines available`：重開腳本產生了新 token，舊連結是 401；或 runner 掛了而 hub 還活著。腳本最好沿用固定 token。

私人細節：用 `qmd.sh --private` 搜尋「HAPI 測試環境」。
