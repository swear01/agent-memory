---
title: "GitHub Actions 不啟動：PR 衝突、reopen 或 tag 沒觸發、startup_failure、runner 沒接單、帳單限制與 422 disabled"
scope: tools/github
status: active
updated: 2026-12-29
tags: [github-actions, startup_failure, macos-runner, fork, release]
---

# GitHub Actions 不啟動

## 完全沒有 run

- **PR 只有 `push` 的 workflow 有跑。** `gh pr view <n> --json mergeable` 是 `CONFLICTING` 時不會建立 `pull_request` run；等待、空 commit、rerun 都沒用，要 rebase。
- **close 再 reopen 沒觸發。** 用同一個 SHA 推臨時分支，可以跑 push 觸發的 workflow；有 path filter 或只看 main 的不會跑。
- **workflow 用 `GITHUB_TOKEN` 開的 PR，CI 停在 `action_required`、0 個 job。** 要自動合併時，給 CI 加 `workflow_dispatch`，用 `gh workflow run ci.yml --ref <分支>` 啟動，再用 `gh run list --workflow ci.yml --event workflow_dispatch --commit <sha>` 找到該 run，`gh run watch --exit-status` 通過後以 `--match-head-commit` 合併（job 需要 `actions: write`）。用這個 token 合併也不會觸發 push workflow，部署要另外 dispatch。PR 關閉或合併後，那個等核准的 run 會顯示成 `failure`，job 數仍是 0，不是測試失敗。人工處理則 close 再 reopen。
- **`gh run list` 裡 `workflow_run` 的 `headBranch` 是預設分支，不是 PR 的分支。** 用 PR 分支名過濾會永遠等不到，改用時間或 PR 結果判斷。
- **tag 觸發的 Release 沒跑。** 在還沒有 release 時，刪掉遠端 tag，再重推同一個 annotated tag 物件。
- **修好 workflow 後 rerun 舊的 tag run，新 job 仍沒出現。** rerun 沿用原 run 那個 commit 的 workflow 檔。要發新版本，或把 tag 移到含新 workflow 的 commit 再推（改寫公開的 tag，先取得同意）。
- **dispatch 回 422 `Actions has been disabled for this repository`。** API 顯示 enabled 時也可能發生，用 API 重存 permissions 曾無效，要由擁有者從網頁恢復。先看 security log 是誰停用的，必要時開 Support ticket。發版前先手動觸發一個小 workflow 確認。

## run 幾秒內失敗或取消，沒有任何 step

看 annotation，不要只看步驟或 log：

- `The job was not started because recent account payments have failed or your spending limit needs to be increased.`：停止重跑，請帳號擁有者處理；不代表程式有錯，也不代表通過。
- `The job was not acquired by Runner of type hosted` 是 runner 容量不足，直接 rerun。零秒就取消時，也查 runner image 是否已退役（例如 `macos-14`）。
- **所有 workflow 都是 `startup_failure`，狀態頁正常。** 曾在約 35 分鐘後自行恢復。這種 run 不能 rerun；期間不要拿原本綠的 run 來試探，它會被改寫成 `startup_failure`，恢復後再 rerun 才會回綠。

## fork 每天產生大量沒用的 run

fork 會帶著上游的 bot workflow，缺 secret 就一直失敗。推測這會讓 fork 被防濫用機制停用。用 `gh workflow disable <name>` 關掉；這是 repo 狀態，force-push 不會還原。

私人細節：私人庫 `projects/hapi/fork-ci-notes.md`
