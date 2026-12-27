---
title: PR 的 base.sha 是舊的：跑到舊的 trusted workflow，或審查意見都在無關檔案
scope: tools/github
status: active
updated: 2026-12-28
tags: [github, pull-request, base-sha, workflow, code-review, fork]
---

# PR 的 base.sha 是舊的

base 分支已經更新，既有 PR 仍可能保留舊的 `base.sha`。兩種症狀：

- 審查或檢查 workflow 已在 main 更新，PR 仍 checkout 到舊版 trusted workflow，即使 `base.ref` 是 `main`。
- 在 fork 開的鏡像 PR，bot 的意見全在 PR 沒改的檔案，變更檔數遠多於實際（顯示 46 個，實際幾個）。base 分支落後上游；把它快轉到最新後，重跑審查看到的還是舊 diff。

做法：

1. `gh api repos/<owner>/<repo>/pulls/<n> --jq '.base.sha, .changed_files'`，`base.sha` 要等於 base 分支目前的 SHA，檔數要符合自己的改動。
2. 不符時對每個已開的 PR `PATCH {"base":"<同一個分支>"}`，會刷新 base SHA，不改 head，也不用重推。
3. 再觸發審查：修改 PR 說明觸發 `edited` 事件，或請有權限的 maintainer rerun。